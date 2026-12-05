using UnityEngine;

public class LevelBlocksHandler
{
    private readonly Transform _cameraTransform;
    private readonly LevelBlock[] _levelBlocks;
    private int _currentBlockActiveIndex;

    private bool HasNextBlock => _currentBlockActiveIndex < _levelBlocks.Length - 1;

    public LevelBlocksHandler(LevelBlock[] levelBlocks,
        LevelBlockContentGrouper levelBlockContentGrouper, Transform cameraTransform)
    {
        _levelBlocks = levelBlocks;
        _cameraTransform = cameraTransform;

        ActivityHandler activityHandler = new ActivityHandler(cameraTransform);
        foreach (LevelBlock levelBlock in _levelBlocks)
        {
            levelBlock.Init(activityHandler, levelBlockContentGrouper);
        }
    }

    public void ActivateInitialBlocks(float startPositionX)
    {
        if (_levelBlocks.Length == 0)
        {
            return;
        }

        while (HasNextBlock && startPositionX > _levelBlocks[_currentBlockActiveIndex + 1].PointDisablePreviousBlockX)
        {
            _currentBlockActiveIndex++;
        }

        _levelBlocks[_currentBlockActiveIndex].Activate();
        if (HasNextBlock && startPositionX > _levelBlocks[_currentBlockActiveIndex].PointEnableNextBlockX)
        {
            _levelBlocks[_currentBlockActiveIndex + 1].Activate();
        }
    }

    public void TrySwitchToNextBlock()
    {
        if (!HasNextBlock)
        {
            return;
        }

        LevelBlock currentBlock = _levelBlocks[_currentBlockActiveIndex];
        float cameraPositionX = _cameraTransform.position.x;
        if (cameraPositionX <= currentBlock.PointEnableNextBlockX)
        {
            return;
        }

        LevelBlock nextBlock = _levelBlocks[_currentBlockActiveIndex + 1];
        nextBlock.Activate();
        if (cameraPositionX > nextBlock.PointDisablePreviousBlockX)
        {
            currentBlock.Deactivate();
            _currentBlockActiveIndex++;
        }
    }

    public void DeactivateAllBlocks()
    {
        foreach (LevelBlock levelBlock in _levelBlocks)
        {
            if (levelBlock != null)
            {
                levelBlock.Deactivate();
            }
        }
    }
}
