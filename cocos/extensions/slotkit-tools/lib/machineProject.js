'use strict';

// Creates and checks machine files. This part does not need the Cocos editor, so it can be tested on its own.

const { randomUUID } = require('node:crypto');
const { existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } = require('node:fs');
const { basename, join } = require('node:path');
const { SlotKitAssets } = require('./assets');
const { MachineBuilder } = require('./machineBuilder');
const { writePrefab } = require('./nodeTree');
const { readMachine } = require('./rules');

const TARGET_FOLDER = 'slot-machines';

const templateFolder = projectPath => join(projectPath, 'assets', 'slotkit', 'content', 'machines');

function listTemplates(projectPath)
{
    return readdirSync(templateFolder(projectPath))
        .filter(name => name.endsWith('.json'))
        .map(name => basename(name, '.json'));
}

/** Why this name cannot be used, or null when it can. */
function findNameProblem(projectPath, name)
{
    if (!/^[\w][\w -]*$/.test(name))
    {
        return 'Use only letters, numbers and spaces in the name.';
    }
    if (existsSync(join(projectPath, 'assets', TARGET_FOLDER, name)))
    {
        return `assets/${TARGET_FOLDER}/${name} already exists. Choose another name.`;
    }
    return null;
}

/** Creates a machine file and a finished prefab, and returns the folder with both. */
function createMachine(projectPath, { name, template, use3dReels })
{
    const nameProblem = findNameProblem(projectPath, name);
    if (nameProblem)
    {
        throw new Error(nameProblem);
    }

    // The first "name" in a machine file is the name of the machine
    const text = readFileSync(join(templateFolder(projectPath), `${template}.json`), 'utf8').replace(/"name": "[^"]*"/, `"name": "${name}"`);
    const { machine, problems } = readMachine(JSON.parse(text));
    if (!machine)
    {
        throw new Error(problems.join('\n'));
    }

    const fileUuid = randomUUID();
    const root = new MachineBuilder(new SlotKitAssets(projectPath), machine, fileUuid, name, use3dReels).build();
    const folder = join(projectPath, 'assets', TARGET_FOLDER, name);
    mkdirSync(folder, { recursive: true });
    writeFileSync(join(folder, `${name}.json`), text);
    writeFileSync(join(folder, `${name}.json.meta`), jsonMeta(fileUuid));
    writeFileSync(join(folder, `${name}.prefab`), writePrefab(root));
    return folder;
}

function jsonMeta(uuid)
{
    const meta = { ver: '2.0.1', importer: 'json', imported: true, uuid, files: ['.json'], subMetas: {}, userData: {} };
    return JSON.stringify(meta, null, 2) + '\n';
}

/** Checks every machine file below a folder. Returns a list of { file, problems }. */
function checkMachines(folder)
{
    const results = [];
    for (const entry of readdirSync(folder, { withFileTypes: true, recursive: true }))
    {
        if (!entry.isFile() || !entry.name.endsWith('.json'))
        {
            continue;
        }
        const file = join(entry.parentPath ?? entry.path, entry.name);
        const problems = checkFile(readFileSync(file, 'utf8'));
        if (problems)
        {
            results.push({ file, problems });
        }
    }
    return results;
}

/** The problems of one file, or null when it is some other kind of JSON file. */
function checkFile(text)
{
    if (!text.includes('"reelStrips"'))
    {
        return null;
    }
    try
    {
        return readMachine(JSON.parse(text)).problems;
    }
    catch (error)
    {
        return [`This is not correct JSON: ${error.message}`];
    }
}

module.exports = { listTemplates, findNameProblem, createMachine, checkMachines, jsonMeta };
