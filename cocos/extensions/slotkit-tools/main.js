'use strict';

// The SlotKit menu in Cocos Creator. The work itself is done in lib/machineProject.js.

const { join, relative } = require('node:path');
const { checkMachines, createMachine, listTemplates } = require('./lib/machineProject');

const projectPath = () => Editor.Project.path;

exports.load = function () {};
exports.unload = function () {};

exports.methods = {
    openNewMachine()
    {
        Editor.Panel.open('slotkit-tools');
    },

    listTemplates()
    {
        return listTemplates(projectPath());
    },

    /** Returns null when it worked, or a message that says what went wrong. */
    async createMachine(choices)
    {
        try
        {
            createMachine(projectPath(), choices);
            await Editor.Message.request('asset-db', 'refresh-asset', 'db://assets');
            return null;
        }
        catch (error)
        {
            return error.message;
        }
    },

    async checkMachines()
    {
        const assets = join(projectPath(), 'assets');
        const results = checkMachines(assets);
        const broken = results.filter(result => result.problems.length > 0);
        const detail = broken.map(({ file, problems }) => `${relative(assets, file)}\n- ${problems.join('\n- ')}`).join('\n\n');
        if (broken.length > 0)
        {
            await Editor.Dialog.error('Some machine files have mistakes.', { title: 'SlotKit', detail });
            return;
        }
        await Editor.Dialog.info(`All ${results.length} machine files are correct.`, { title: 'SlotKit' });
    },
};
