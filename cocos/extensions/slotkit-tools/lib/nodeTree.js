'use strict';

// Describes nodes and components as simple objects, and writes them as a Cocos prefab or scene file.

const { uuidFromText } = require('./uuids');

const UI_LAYER = 33554432;
const DEFAULT_LAYER = 1073741824;

class TreeNode
{
    constructor(name, x = 0, y = 0)
    {
        this.name = name;
        this.position = { x, y, z: 0 };
        this.children = [];
        this.components = [];
        this.active = true;
        this.layer = UI_LAYER;
    }

    addChild(child)
    {
        this.children.push(child);
        return child;
    }

    /** Type is a Cocos type such as "cc.Sprite", or the short uuid of a script. */
    addComponent(type, properties)
    {
        const component = new TreeComponent(type, properties);
        this.components.push(component);
        return component;
    }
}

class TreeComponent
{
    constructor(type, properties)
    {
        this.type = type;
        this.properties = properties;
    }
}

const vector = (x, y, z) => ({ __type__: 'cc.Vec3', x, y, z });

/** Writes a list of objects that point to each other by their place in the list, like Cocos does. */
class TreeWriter
{
    constructor(seed, isPrefab)
    {
        this.seed = seed;
        this.isPrefab = isPrefab;
        this.objects = [];
        this.placeOf = new Map();
        this.idCount = 0;
    }

    reserve(item)
    {
        this.placeOf.set(item, this.objects.length);
        this.objects.push(null);
        return this.objects.length - 1;
    }

    add(object)
    {
        this.objects.push(object);
        return { __id__: this.objects.length - 1 };
    }

    nextId()
    {
        this.idCount++;
        return Buffer.from(uuidFromText(`${this.seed}/${this.idCount}`).replace(/-/g, ''), 'hex').toString('base64').slice(0, 22);
    }

    reserveAll(node)
    {
        this.reserve(node);
        node.components.forEach(component => this.reserve(component));
        node.children.forEach(child => this.reserveAll(child));
    }

    pointTo(item)
    {
        return { __id__: this.placeOf.get(item) };
    }

    // Replaces every node and component inside a property by a pointer to it
    convert(value)
    {
        if (value instanceof TreeNode || value instanceof TreeComponent)
        {
            return this.pointTo(value);
        }
        return Array.isArray(value) ? value.map(entry => this.convert(entry)) : value;
    }

    writeNode(node, parentPointer, rootPointer)
    {
        const { x, y, z } = node.position;
        const prefabInfo = this.isPrefab
            ? this.add({
                __type__: 'cc.PrefabInfo',
                root: rootPointer,
                asset: { __id__: 0 },
                fileId: this.nextId(),
                instance: null,
                targetOverrides: null,
                nestedPrefabInstanceRoots: null,
            })
            : null;
        this.objects[this.placeOf.get(node)] = {
            __type__: 'cc.Node',
            _name: node.name,
            _objFlags: 0,
            __editorExtras__: {},
            _parent: parentPointer,
            _children: node.children.map(child => this.pointTo(child)),
            _active: node.active,
            _components: node.components.map(component => this.pointTo(component)),
            _prefab: prefabInfo,
            _lpos: vector(x, y, z),
            _lrot: { __type__: 'cc.Quat', x: 0, y: 0, z: 0, w: 1 },
            _lscale: vector(1, 1, 1),
            _mobility: 0,
            _layer: node.layer,
            _euler: vector(0, 0, 0),
            _id: this.isPrefab ? '' : this.nextId(),
        };
        node.components.forEach(component => this.writeComponent(component, node));
        node.children.forEach(child => this.writeNode(child, this.pointTo(node), rootPointer));
    }

    writeComponent(component, node)
    {
        const written = {
            __type__: component.type,
            _name: '',
            _objFlags: 0,
            __editorExtras__: {},
            node: this.pointTo(node),
            _enabled: true,
            __prefab: this.isPrefab ? this.add({ __type__: 'cc.CompPrefabInfo', fileId: this.nextId() }) : null,
        };
        for (const [name, value] of Object.entries(component.properties))
        {
            written[name] = this.convert(value);
        }
        written._id = this.isPrefab ? '' : this.nextId();
        this.objects[this.placeOf.get(component)] = written;
    }
}

function toText(objects)
{
    return JSON.stringify(objects, null, 2) + '\n';
}

function writePrefab(root)
{
    const writer = new TreeWriter(root.name, true);
    writer.objects.push({
        __type__: 'cc.Prefab',
        _name: root.name,
        _objFlags: 0,
        __editorExtras__: {},
        _native: '',
        data: { __id__: 1 },
        optimizationPolicy: 0,
        persistent: false,
    });
    writer.reserveAll(root);
    writer.writeNode(root, null, { __id__: 1 });
    return toText(writer.objects);
}

function writeScene(name, roots, sceneUuid)
{
    const writer = new TreeWriter(name, false);
    writer.objects.push({ __type__: 'cc.SceneAsset', _name: name, _objFlags: 0, __editorExtras__: {}, _native: '', scene: { __id__: 1 } }, null);
    roots.forEach(root => writer.reserveAll(root));
    roots.forEach(root => writer.writeNode(root, { __id__: 1 }, null));
    const globals = writer.add({
        __type__: 'cc.SceneGlobals',
        bakedWithStationaryMainLight: false,
        bakedWithHighpLightmap: false,
    });
    writer.objects[1] = {
        __type__: 'cc.Scene',
        _name: name,
        _objFlags: 0,
        __editorExtras__: {},
        _parent: null,
        _children: roots.map(root => writer.pointTo(root)),
        _active: true,
        _components: [],
        _prefab: null,
        _lpos: vector(0, 0, 0),
        _lrot: { __type__: 'cc.Quat', x: 0, y: 0, z: 0, w: 1 },
        _lscale: vector(1, 1, 1),
        _mobility: 0,
        _layer: DEFAULT_LAYER,
        _euler: vector(0, 0, 0),
        autoReleaseAssets: false,
        _globals: globals,
        _id: sceneUuid,
    };
    const settings = {
        ambient: 'cc.AmbientInfo',
        shadows: 'cc.ShadowsInfo',
        _skybox: 'cc.SkyboxInfo',
        fog: 'cc.FogInfo',
        octree: 'cc.OctreeInfo',
        skin: 'cc.SkinInfo',
        lightProbeInfo: 'cc.LightProbeInfo',
        postSettings: 'cc.PostSettingsInfo',
    };
    for (const [property, type] of Object.entries(settings))
    {
        writer.objects[globals.__id__][property] = writer.add({ __type__: type });
    }
    return toText(writer.objects);
}

module.exports = { TreeNode, writePrefab, writeScene };
