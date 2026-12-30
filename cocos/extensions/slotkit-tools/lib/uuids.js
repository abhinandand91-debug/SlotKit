'use strict';

// Cocos Creator refers to assets by the uuid in their .meta file.

const { createHash } = require('node:crypto');
const { existsSync, readFileSync } = require('node:fs');

const BASE64 = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/';

/** A uuid that is always the same for the same text, so files do not change when they are made again. */
function uuidFromText(text)
{
    const hash = createHash('sha256').update(text).digest('hex');
    const variant = ((parseInt(hash[16], 16) & 3) | 8).toString(16);
    return [hash.slice(0, 8), hash.slice(8, 12), '4' + hash.slice(13, 16), variant + hash.slice(17, 20), hash.slice(20, 32)].join('-');
}

/** Scenes and prefabs use a short form of a script's uuid as the type of its component. */
function shortenUuid(uuid)
{
    const hex = uuid.replace(/-/g, '');
    let short = hex.slice(0, 5);
    for (let index = 5; index < hex.length; index += 3)
    {
        const value = parseInt(hex.slice(index, index + 3), 16);
        short += BASE64[value >> 6] + BASE64[value & 63];
    }
    return short;
}

function readUuid(assetPath)
{
    const metaPath = assetPath + '.meta';
    if (!existsSync(metaPath))
    {
        throw new Error(`${metaPath} is missing. Open the project in Cocos Creator once, or run tools/make-content.mjs.`);
    }
    return JSON.parse(readFileSync(metaPath, 'utf8')).uuid;
}

module.exports = { uuidFromText, shortenUuid, readUuid };
