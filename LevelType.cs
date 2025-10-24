namespace BBB
{
    public enum LevelType
    {
        Classic,        // Current bottom-left to top-right platformer style
        WallBarrier,    // Big wall across middle that player must navigate around/through
        DenseWall,      // Very dense wall variation with multiple barriers and tight spaces
        Maze,           // Dense bubble formations creating maze-like paths
        Islands,        // Scattered floating platforms with gaps
        Vertical,       // Tall narrow level emphasizing vertical movement
        Spiral,         // Curved path spiraling upward
        Chambers,       // Multiple rooms connected by passages
        Bridge,         // Long horizontal level with bridge-building challenges
    }
}