import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { describe, expect, it } from 'vitest';

const root = join(__dirname, '..', '..');
const unityPackage = join(root, 'unity', 'Packages', 'com.abhinandan.slotkit');
const cocosContent = join(root, 'cocos', 'assets', 'slotkit', 'content');

const folders = [
    ['machines', [join(unityPackage, 'Content', 'Machines'), join(cocosContent, 'machines')]],
    ['art/symbols', [join(unityPackage, 'Content', 'Art', 'symbols'), join(cocosContent, 'art', 'symbols')]],
    ['art/ui', [join(unityPackage, 'Content', 'Art', 'ui'), join(cocosContent, 'art', 'ui')]],
    ['sounds', [join(unityPackage, 'Content', 'Sounds'), join(cocosContent, 'sounds')]],
    ['test-spins', [join(unityPackage, 'Tests', 'Data')]],
] as const;

// Run tools/sync-shared.sh when this fails
describe('Files that both engines share', () =>
{
    it.each(folders)('%s is the same everywhere', (name, copies) =>
    {
        const original = join(root, 'shared', name);
        const files = readdirSync(original).filter(file => !file.startsWith('.'));
        expect(files.length).toBeGreaterThan(0);
        for (const copy of copies)
        {
            for (const file of files)
            {
                expect(readFileSync(join(copy, file)).equals(readFileSync(join(original, file))), join(copy, file)).toBe(true);
            }
        }
    });
});
