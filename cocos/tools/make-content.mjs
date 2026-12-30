// For the makers of SlotKit. Run it after changing scripts, art or machine files:
//   node tools/make-content.mjs
// It writes the missing .meta files, the rules for the editor extension, the prefabs and the demo scenes.
import { existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { basename, dirname, extname, join, relative } from 'node:path';
import { fileURLToPath } from 'node:url';
import { buildSync } from 'esbuild';

const project = join(dirname(fileURLToPath(import.meta.url)), '..');
const extension = join(project, 'extensions', 'slotkit-tools');
const assets = join(project, 'assets');

// The parts of a picture that keep their size when it is stretched
const BORDERS = { panel: [32, 32], button: [32, 32], reel: [12, 0] };

// The Cocos editor cannot run TypeScript, so it gets the same rules as one JavaScript file
buildSync({
    entryPoints: [join(assets, 'slotkit', 'rules', 'machine', 'MachineReader.ts')],
    outfile: join(extension, 'lib', 'rules.js'),
    bundle: true,
    format: 'cjs',
    target: 'es2020',
    tsconfigRaw: '{}',
    banner: { js: '// Made by tools/make-content.mjs from assets/slotkit/rules. Do not edit.' },
});

const require = createRequire(import.meta.url);
const { uuidFromText, readUuid } = require(join(extension, 'lib', 'uuids.js'));
const { SlotKitAssets } = require(join(extension, 'lib', 'assets.js'));
const { MachineBuilder } = require(join(extension, 'lib', 'machineBuilder.js'));
const { TreeNode, writePrefab, writeScene } = require(join(extension, 'lib', 'nodeTree.js'));
const { readMachine } = require(join(extension, 'lib', 'rules.js'));

const simpleMeta = (ver, importer, files, userData = {}) => ({ ver, importer, imported: true, files, subMetas: {}, userData });

function pictureMeta(path, uuid)
{
    // The size is at a fixed place in every PNG file
    const header = readFileSync(path).subarray(16, 24);
    const width = header.readUInt32BE(0);
    const height = header.readUInt32BE(4);
    const name = basename(path, '.png');
    const [sideBorder, topBorder] = BORDERS[name] ?? [0, 0];
    const wrap = { wrapModeS: 'clamp-to-edge', wrapModeT: 'clamp-to-edge' };
    const texture = {
        importer: 'texture',
        uuid: `${uuid}@6c48a`,
        displayName: name,
        id: '6c48a',
        name: 'texture',
        userData: {
            ...wrap,
            minfilter: 'linear',
            magfilter: 'linear',
            mipfilter: 'none',
            anisotropy: 0,
            isUuid: true,
            imageUuidOrDatabaseUri: uuid,
            visible: false,
        },
        ver: '1.0.22',
        imported: true,
        files: ['.json'],
        subMetas: {},
    };
    const spriteFrame = {
        importer: 'sprite-frame',
        uuid: `${uuid}@f9941`,
        displayName: name,
        id: 'f9941',
        name: 'spriteFrame',
        userData: {
            ...wrap,
            imageUuidOrDatabaseUri: `${uuid}@6c48a`,
            isUuid: true,
            trimType: 'none',
            trimThreshold: 1,
            packable: true,
            rotated: false,
            borderLeft: sideBorder,
            borderRight: sideBorder,
            borderTop: topBorder,
            borderBottom: topBorder,
            offsetX: 0,
            offsetY: 0,
            trimX: 0,
            trimY: 0,
            width,
            height,
            rawWidth: width,
            rawHeight: height,
            pixelsToUnit: 100,
            pivotX: 0.5,
            pivotY: 0.5,
            meshType: 0,
        },
        ver: '1.0.12',
        imported: true,
        files: ['.json'],
        subMetas: {},
    };
    const userData = { type: 'sprite-frame', fixAlphaTransparencyArtifacts: false, hasAlpha: true, redirect: `${uuid}@6c48a` };
    return { ...simpleMeta('1.0.27', 'image', ['.json', '.png'], userData), subMetas: { '6c48a': texture, f9941: spriteFrame } };
}

function metaFor(path, isFolder, uuid)
{
    if (isFolder)
    {
        return simpleMeta('1.2.0', 'directory', []);
    }
    switch (extname(path))
    {
        case '.ts':
            return simpleMeta('4.0.24', 'typescript', []);
        case '.json':
            return simpleMeta('2.0.1', 'json', ['.json']);
        case '.png':
            return pictureMeta(path, uuid);
        case '.wav':
            return simpleMeta('1.0.0', 'audio-clip', ['.json', '.wav'], { downloadMode: 0 });
        case '.prefab':
            return simpleMeta('1.1.50', 'prefab', ['.json'], { syncNodeName: basename(path, '.prefab') });
        case '.scene':
            return simpleMeta('1.1.50', 'scene', ['.json']);
        default:
            return null;
    }
}

// An existing .meta file is never changed: other files may already use its uuid
function writeMissingMetas(folder)
{
    for (const entry of readdirSync(folder, { withFileTypes: true }))
    {
        const path = join(folder, entry.name);
        const uuid = uuidFromText(relative(project, path));
        const meta = entry.name.startsWith('.') ? null : metaFor(path, entry.isDirectory(), uuid);
        if (meta && !existsSync(`${path}.meta`))
        {
            writeFileSync(`${path}.meta`, JSON.stringify({ ...meta, uuid }, null, 2) + '\n');
        }
        if (entry.isDirectory())
        {
            writeMissingMetas(path);
        }
    }
}

function makeCanvas(isPerspective)
{
    const canvas = new TreeNode('Canvas', 960, 540);
    const cameraNode = canvas.addChild(new TreeNode('Camera'));
    // Far away, 3D reels at the sides are seen almost from the front
    const distance = isPerspective ? 2015 : 1000;
    cameraNode.position.z = distance;
    cameraNode.layer = 1073741824;

    // With this angle the camera sees exactly 1080 pixels from top to bottom
    const angle = (2 * Math.atan(540 / distance) * 180) / Math.PI;
    const camera = cameraNode.addComponent('cc.Camera', {
        _projection: isPerspective ? 1 : 0,
        _priority: 0,
        _fov: angle,
        _fovAxis: 0,
        _orthoHeight: 540,
        _near: 1,
        _far: 3000,
        _color: { __type__: 'cc.Color', r: 33, g: 20, b: 74, a: 255 },
        _depth: 1,
        _stencil: 0,
        _clearFlags: 7,
        _visibility: 1108344832,
    });
    canvas.addComponent('cc.UITransform', {
        _contentSize: { __type__: 'cc.Size', width: 1920, height: 1080 },
        _anchorPoint: { __type__: 'cc.Vec2', x: 0.5, y: 0.5 },
    });
    // When this is on, Cocos always moves the camera to a distance of 1000
    canvas.addComponent('cc.Canvas', { _cameraComponent: camera, _alignCanvasWithScreen: !isPerspective });
    return { canvas, camera };
}

function makeMachine(name, fileName, use3dReels)
{
    const file = join(assets, 'slotkit', 'content', 'machines', `${fileName}.json`);
    const { machine, problems } = readMachine(JSON.parse(readFileSync(file, 'utf8')));
    if (!machine)
    {
        throw new Error(problems.join('\n'));
    }
    const builder = new MachineBuilder(new SlotKitAssets(project), machine, readUuid(file), name, use3dReels);
    writeFileSync(join(assets, 'slotkit', 'prefabs', `${name}.prefab`), writePrefab(builder.build()));

    const { canvas, camera } = makeCanvas(use3dReels);
    canvas.addChild(builder.build(use3dReels ? camera : null));
    const scenePath = join(assets, 'demo', `${name}.scene`);
    const sceneUuid = existsSync(`${scenePath}.meta`) ? readUuid(scenePath) : uuidFromText(relative(project, scenePath));
    writeFileSync(scenePath, writeScene(name, [canvas], sceneUuid));
}

mkdirSync(join(assets, 'slotkit', 'prefabs'), { recursive: true });
mkdirSync(join(assets, 'demo'), { recursive: true });
writeMissingMetas(assets);
makeMachine('Classic 3x3', 'classic-3x3', false);
makeMachine('Fruit 5x3', 'fruit-5x3', false);
makeMachine('Fruit 5x3 Bonus', 'fruit-5x3-bonus', false);
makeMachine('Fruit 5x3 Bonus 3D', 'fruit-5x3-bonus', true);
writeMissingMetas(assets);
console.log('Prefabs and demo scenes are ready.');
