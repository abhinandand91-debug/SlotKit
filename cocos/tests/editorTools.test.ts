import { cpSync, existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

const project = join(__dirname, '..');
const require = createRequire(import.meta.url);
const tools = require(join(project, 'extensions', 'slotkit-tools', 'lib', 'machineProject.js'));

/** Every { __id__ } in a prefab must point to an object that exists. */
function findBrokenPointers(value: unknown, count: number): number[]
{
    if (value === null || typeof value !== 'object')
    {
        return [];
    }
    const pointer = (value as { __id__?: number }).__id__;
    if (pointer !== undefined)
    {
        return pointer >= 0 && pointer < count ? [] : [pointer];
    }
    return Object.values(value).flatMap(entry => findBrokenPointers(entry, count));
}

describe('SlotKit menu in Cocos Creator', () =>
{
    let copy: string;

    beforeEach(() =>
    {
        copy = mkdtempSync(join(tmpdir(), 'slotkit-test-'));
        cpSync(join(project, 'assets', 'slotkit'), join(copy, 'assets', 'slotkit'), { recursive: true });
    });

    afterEach(() => rmSync(copy, { recursive: true }));

    it.each([
        ['classic-3x3', false],
        ['fruit-5x3', true],
        ['fruit-5x3-bonus', false],
    ])('creates a machine from %s', (template, use3dReels) =>
    {
        const folder = tools.createMachine(copy, { name: 'Test Slot', template, use3dReels });
        const machine = JSON.parse(readFileSync(join(folder, 'Test Slot.json'), 'utf8'));
        expect(machine.name).toBe('Test Slot');

        const prefab = JSON.parse(readFileSync(join(folder, 'Test Slot.prefab'), 'utf8'));
        expect(prefab).not.toContain(null);
        expect(findBrokenPointers(prefab, prefab.length)).toEqual([]);
        expect(tools.findNameProblem(copy, 'Test Slot')).toContain('already exists');
    });

    it.each(['', 'a/b', '../up', 'say "hi"'])('refuses the name "%s"', badName =>
    {
        expect(tools.findNameProblem(copy, badName)).not.toBeNull();
        expect(() => tools.createMachine(copy, { name: badName, template: 'fruit-5x3', use3dReels: false })).toThrow();
        expect(existsSync(join(copy, 'assets', 'slot-machines'))).toBe(false);
    });

    it('finds mistakes in machine files, and ignores other JSON files', () =>
    {
        writeFileSync(join(copy, 'assets', 'broken.json'), '{ "reelStrips": [ }');
        writeFileSync(join(copy, 'assets', 'other.json'), '{ "hello": 1 }');
        const results: { file: string; problems: string[] }[] = tools.checkMachines(join(copy, 'assets'));
        expect(results).toHaveLength(4);
        const broken = results.filter(result => result.problems.length > 0);
        expect(broken).toHaveLength(1);
        expect(broken[0].problems[0]).toContain('not correct JSON');
    });
});
