'use strict';

const { join } = require('node:path');
const { readUuid, shortenUuid } = require('./uuids');

/** Finds SlotKit's own files in a project by their names. */
class SlotKitAssets
{
    constructor(projectPath)
    {
        this.folder = join(projectPath, 'assets', 'slotkit');
    }

    picture(name)
    {
        const uuid = readUuid(join(this.folder, 'content', 'art', `${name}.png`));
        return { __uuid__: `${uuid}@f9941`, __expectedType__: 'cc.SpriteFrame' };
    }

    sound(name)
    {
        return { __uuid__: readUuid(join(this.folder, 'content', 'sounds', `${name}.wav`)), __expectedType__: 'cc.AudioClip' };
    }

    /** The type of a script's component in scene and prefab files. */
    script(name)
    {
        return shortenUuid(readUuid(join(this.folder, 'parts', `${name}.ts`)));
    }
}

module.exports = { SlotKitAssets };
