const SPEED_UP_TIME = 0.2;
const LANDING_TIME = 0.4;

/** How far the reel goes past its stop before it settles. 1.7 is the usual value for this kind of bounce. */
const BOUNCE = 1.70158;

/** The landing curve starts this many times faster than its average, so the speed does not jump. */
const LANDING_START_SPEED = 3 + BOUNCE;

/**
 * The movement of one reel: it speeds up, turns at full speed and lands with a small bounce.
 * It only counts rows and knows nothing about graphics, so it is easy to test.
 */
export class ReelMotion
{
    private readonly speedUpRows: number;
    private readonly landingRows: number;
    private time = 0;
    private fullSpeedTime = 0;
    private moving = false;
    private totalRows = 0;
    private remainingRows = 0;

    public constructor(private readonly rowsPerSecond: number)
    {
        this.speedUpRows = (rowsPerSecond * SPEED_UP_TIME) / 2;
        this.landingRows = (rowsPerSecond * LANDING_TIME) / LANDING_START_SPEED;
    }

    public get isMoving(): boolean
    {
        return this.moving;
    }

    /** How many rows this whole spin moves. */
    public get rowsInSpin(): number
    {
        return this.totalRows;
    }

    /** How many rows are left. It is 0 at the end, and a little below 0 during the bounce. */
    public get rowsLeft(): number
    {
        return this.remainingRows;
    }

    public start(secondsAtFullSpeed: number): void
    {
        // The reel must end exactly on a row, so the number of rows is rounded up and the time follows from it
        this.totalRows = Math.ceil(this.speedUpRows + this.rowsPerSecond * secondsAtFullSpeed + this.landingRows);
        this.fullSpeedTime = (this.totalRows - this.speedUpRows - this.landingRows) / this.rowsPerSecond;
        this.remainingRows = this.totalRows;
        this.time = 0;
        this.moving = true;
    }

    public advance(seconds: number): void
    {
        this.time += seconds;
        const landingStart = SPEED_UP_TIME + this.fullSpeedTime;
        if (this.time >= landingStart + LANDING_TIME)
        {
            this.remainingRows = 0;
            this.moving = false;
        }
        else if (this.time >= landingStart)
        {
            this.remainingRows = this.landingRows * this.rowsLeftInLanding((this.time - landingStart) / LANDING_TIME);
        }
        else if (this.time >= SPEED_UP_TIME)
        {
            this.remainingRows = this.totalRows - this.speedUpRows - this.rowsPerSecond * (this.time - SPEED_UP_TIME);
        }
        else
        {
            this.remainingRows = this.totalRows - this.speedUpRows * (this.time / SPEED_UP_TIME) ** 2;
        }
    }

    // Goes from 1 to 0, but dips below 0 on the way. Animators call this curve "ease out back".
    private rowsLeftInLanding(progress: number): number
    {
        const remaining = 1 - progress;
        return remaining * remaining * ((BOUNCE + 1) * remaining - BOUNCE);
    }
}
