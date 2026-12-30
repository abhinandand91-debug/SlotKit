'use strict';

// The window behind SlotKit > New Slot Machine.

module.exports = Editor.Panel.define({
    template: `
        <div class="form">
            <ui-prop><ui-label slot="label">Name</ui-label><ui-input slot="content" class="name" value="My Slot"></ui-input></ui-prop>
            <ui-prop><ui-label slot="label">Start From</ui-label><ui-select slot="content" class="template"></ui-select></ui-prop>
            <ui-prop><ui-label slot="label">3D Reels</ui-label><ui-checkbox slot="content" class="drums"></ui-checkbox></ui-prop>
            <ui-button class="create" type="success">Create</ui-button>
            <p class="result">Creates a machine file and a prefab in assets/slot-machines. Drag the prefab onto your Canvas.</p>
        </div>`,
    style: '.form { padding: 16px; } .create { margin: 16px 0; width: 100%; } .result { white-space: pre-wrap; line-height: 1.5; }',
    $: { name: '.name', template: '.template', drums: '.drums', create: '.create', result: '.result' },

    async ready()
    {
        const templates = await Editor.Message.request('slotkit-tools', 'list-templates');
        this.$.template.innerHTML = templates.map(name => `<option value="${name}">${name}</option>`).join('');
        this.$.template.value = templates[0];
        this.$.create.addEventListener('confirm', async () =>
        {
            const name = String(this.$.name.value).trim();
            const choices = { name, template: this.$.template.value, use3dReels: Boolean(this.$.drums.value) };
            const problem = await Editor.Message.request('slotkit-tools', 'create-machine', choices);
            this.$.result.textContent = problem ?? `Done! Drag assets/slot-machines/${name}/${name}.prefab onto your Canvas.`;
        });
    },
});
