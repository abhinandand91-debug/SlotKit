import { readFileSync } from 'node:fs';
import { type MachineData } from '../assets/slotkit/rules/machine/MachineData';
import { type MachineDefinition } from '../assets/slotkit/rules/machine/MachineDefinition';
import { readMachine } from '../assets/slotkit/rules/machine/MachineReader';

export const MACHINE_NAMES = ['classic-3x3', 'fruit-5x3', 'fruit-5x3-bonus'];

/** Reads a file from the folder that Unity and Cocos share. */
export function readShared<Content>(path: string): Content
{
    return JSON.parse(readFileSync(new URL(`../../shared/${path}`, import.meta.url), 'utf8')) as Content;
}

export function loadMachine(name: string): MachineDefinition
{
    const { machine, problems } = readMachine(readShared<MachineData>(`machines/${name}.json`));
    if (!machine)
    {
        throw new Error(problems.join('\n'));
    }
    return machine;
}

/** A small machine: 3 reels, 1 row, 1 line. Each strip is seven, bell, wild, star, gem. */
export function smallMachineData(): MachineData
{
    const strip = { symbols: ['seven', 'bell', 'wild', 'star', 'gem'] };
    return {
        formatVersion: 1,
        name: 'Small',
        reels: 3,
        rows: 1,
        symbols: [
            { id: 'seven', kind: 'regular', pays: [{ matches: 3, multiplier: 10 }] },
            {
                id: 'bell',
                kind: 'regular',
                pays: [
                    { matches: 2, multiplier: 2 },
                    { matches: 3, multiplier: 5 },
                ],
            },
            {
                id: 'wild',
                kind: 'wild',
                pays: [
                    { matches: 2, multiplier: 4 },
                    { matches: 3, multiplier: 50 },
                ],
            },
            { id: 'star', kind: 'scatter', pays: [{ matches: 3, multiplier: 3 }] },
            { id: 'gem', kind: 'special' },
        ],
        reelStrips: [strip, strip, strip],
        paylines: [{ rows: [0, 0, 0] }],
        lineBets: [1, 10],
        defaultLineBet: 1,
        startBalance: 100,
        winLevels: { big: 10, mega: 25, epic: 50 },
    };
}

export const SEVEN = 0;
export const BELL = 1;
export const WILD = 2;
export const STAR = 3;
export const GEM = 4;
