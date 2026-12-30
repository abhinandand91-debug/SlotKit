import { type FeatureList } from '../flow/SlotFeature';
import { type MachineDefinition } from '../machine/MachineDefinition';
import { type IRandom } from '../spin/Random';
import { FreeSpinsFeature } from './FreeSpinsFeature';
import { JackpotFeature } from './JackpotFeature';
import { PickBonusFeature } from './PickBonusFeature';

/** Adds every feature that the machine file has settings for. */
export function addStandardFeatures(features: FeatureList, machine: MachineDefinition, random: IRandom): void
{
    if (machine.freeSpins)
    {
        features.add(new FreeSpinsFeature(machine));
    }
    if (machine.pickBonus)
    {
        features.add(new PickBonusFeature(machine, random));
    }
    if (machine.jackpot)
    {
        features.add(new JackpotFeature(machine));
    }
}
