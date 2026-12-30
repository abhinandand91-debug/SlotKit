import { describe, expect, it } from 'vitest';
import { formatCredits } from '../assets/slotkit/parts/hud/creditText';
import { ReelMotion } from '../assets/slotkit/parts/reels/ReelMotion';

const ROWS_PER_SECOND = 22;

describe('ReelMotion', () =>
{
    it.each([1 / 60, 1 / 24, 0.5])('always ends exactly on its stop, with frames of %f seconds', frameTime =>
    {
        const motion = new ReelMotion(ROWS_PER_SECOND);
        motion.start(0.8);
        for (let frame = 0; frame < 1000 && motion.isMoving; frame++)
        {
            motion.advance(frameTime);
        }
        expect([motion.isMoving, motion.rowsLeft]).toEqual([false, 0]);
    });

    it('never jumps, and bounces less than one row', () =>
    {
        const frameTime = 1 / 120;
        const motion = new ReelMotion(ROWS_PER_SECOND);
        motion.start(0.8);
        let previous = motion.rowsLeft;
        let lowest = previous;
        while (motion.isMoving)
        {
            motion.advance(frameTime);
            expect(Math.abs(previous - motion.rowsLeft)).toBeLessThan(ROWS_PER_SECOND * frameTime * 1.2);
            previous = motion.rowsLeft;
            lowest = Math.min(lowest, previous);
        }
        expect(lowest).toBeLessThan(0);
        expect(lowest).toBeGreaterThan(-1);
    });
});

describe('formatCredits', () =>
{
    it.each([
        [0, '0'],
        [999, '999'],
        [12500, '12,500'],
        [1234567, '1,234,567'],
    ])('writes %d as %s', (credits, text) =>
    {
        expect(formatCredits(credits)).toBe(text);
    });
});
