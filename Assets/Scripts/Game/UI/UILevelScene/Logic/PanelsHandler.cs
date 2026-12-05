using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using R3;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PanelsHandler
{
    private ValuesPanelHandler _valuesPanelHandler;
    private Button _buttonPause;
    private SceneSwitch _sceneSwitch;
    private PanelPause _panelPause;
    private PanelScore _panelScore;
    private ViewUILevel _viewUILevel;
    private PausePanelButtonsHandler _pausePanelButtonsHandler;
    private ResultsLevelProvider _resultsLevelProvider;
    private ButtonsControl _buttonsControl;
    private readonly PanelBackgroundHandler _background;
    private GamePause _gamePause;
    private ResultsLevelHandler _resultsLevelHandler;
    private AudioSettingSwitch _audioSettingSwitch;
    private readonly GlobalUIHandler _globalUIHandler;
    private IClickAudio _audioClickAudioHandler;
    
    private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

    public PanelsHandler(ViewUILevel viewUILevel, SceneSwitch sceneSwitch, PausePanelButtonsHandler pausePanelButtonsHandler,
        ButtonsControl buttonsControl, GamePause gamePause, ResultsLevelProvider resultsLevel,
        ResultsLevelHandler resultsLevelUI, AudioSettingSwitch audioSettingSwitch, GlobalUIHandler globalUIHandler, IClickAudio audioClickAudioHandler, ReactiveCommand disposeCommand)
    {
        _valuesPanelHandler = new ValuesPanelHandler();
        _buttonPause = viewUILevel.ButtonPause;
        _sceneSwitch = sceneSwitch;
        _panelPause = viewUILevel.PanelPause;
        _panelScore = viewUILevel.PanelScore;
        _pausePanelButtonsHandler = pausePanelButtonsHandler;
        _buttonsControl = buttonsControl;
        _viewUILevel = viewUILevel;
        _background = new PanelBackgroundHandler(viewUILevel.FrameBackground, _valuesPanelHandler);
        _gamePause = gamePause;
        _resultsLevelProvider = resultsLevel;
        _resultsLevelHandler = resultsLevelUI;
        _audioSettingSwitch = audioSettingSwitch;
        _globalUIHandler = globalUIHandler;
        _audioClickAudioHandler = audioClickAudioHandler;
        _resultsLevelProvider.OnOutCalculateResultsLevel += ActivateScorePanel;
        disposeCommand.Subscribe(_ => { Dispose();});
        StartInit().Forget();
    }
    private void Dispose()
    {
        _resultsLevelProvider.OnOutCalculateResultsLevel -= ActivateScorePanel;
        _buttonsControl?.Deactivate();
        _background.Dispose();
        _cancellationTokenSource.Cancel();
    }
    private async UniTask StartInit()
    {
        _viewUILevel.gameObject.SetActive(true);
        _buttonsControl?.Activate();
        _buttonPause.onClick.AddListener(ActivatePausePanel);

        await _globalUIHandler.Reveal(_valuesPanelHandler.BackgroundDurationFade, _cancellationTokenSource.Token);
    }
    private async void ActivatePausePanel()
    {
        _audioClickAudioHandler.PlayClick();
        _panelPause.RectTransform.localPosition = _valuesPanelHandler.StartPositionPanel;
        _panelPause.gameObject.SetActive(true);
        SubscribePausePanelButtons();
        _buttonPause.onClick.RemoveAllListeners();
        _gamePause.SetPause();
        await WhenAll(_panelPause.RectTransform.DOAnchorPos(
                _valuesPanelHandler.EndPositionPanel,
                _valuesPanelHandler.MovePanelDuration).SetEase(Ease.InOutQuint).SetUpdate(true).WithCancellation(_cancellationTokenSource.Token),
            _background.Show(_cancellationTokenSource.Token)
        );
    }
    private async void DeactivatePausePanel()
    {
        _audioClickAudioHandler.PlayClick();
        ButtonsPausePanelUnsubscribe();
        _panelPause.RectTransform.DOKill();
        await WhenAll(_panelPause.RectTransform.DOAnchorPos(
                _valuesPanelHandler.StartPositionPanel,
                _valuesPanelHandler.MovePanelDuration).SetEase(Ease.InOutQuint).SetUpdate(true).WithCancellation(_cancellationTokenSource.Token),
            _background.Hide(_cancellationTokenSource.Token));
        
        _gamePause.AbortPause();
        _panelPause.gameObject.SetActive(false);
        _buttonPause.onClick.AddListener(ActivatePausePanel);
    }
    private void DeactivatePausePanelAndRestart()
    {
        DeactivatePausePanelToLoad(_sceneSwitch.LoadLastLevel).Forget();
    }

    private void DeactivatePausePanelAndLoadGarage()
    {
        DeactivatePausePanelToLoad(_sceneSwitch.LoadGarage).Forget();
    }

    private async UniTask DeactivatePausePanelToLoad(Func<UniTask<bool>> loadScene)
    {
        _audioClickAudioHandler.PlayClick();
        ButtonsPausePanelUnsubscribe();
        await _globalUIHandler.Cover(_valuesPanelHandler.BackgroundDurationFade, _cancellationTokenSource.Token);
        _gamePause.AbortPauseForLoad();

        if (!await loadScene())
        {
            _gamePause.SetPause();
            SubscribePausePanelButtons();
            await _globalUIHandler.Reveal(_valuesPanelHandler.BackgroundDurationFade, _cancellationTokenSource.Token);
        }
    }

    private async void ActivateScorePanel(ResultsLevel results, ResultsLevel lastResults)
    {
        _panelScore.RectTransform.localPosition = _valuesPanelHandler.StartPositionPanel;
        _panelScore.ButtonGarage.onClick.AddListener(DeactivateScorePanelAndLoadGarage);
        _panelScore.gameObject.SetActive(true);
        _resultsLevelHandler.DisplayOutResultsLevel(results, lastResults);
        await WhenAll(
            _panelScore.RectTransform.DOAnchorPos(
                _valuesPanelHandler.EndPositionPanel,
                _valuesPanelHandler.MovePanelDuration).SetEase(Ease.InOutQuint).WithCancellation(_cancellationTokenSource.Token),
            _background.Show(_cancellationTokenSource.Token));
    }

    private async void DeactivateScorePanelAndLoadGarage()
    {
        _audioClickAudioHandler.PlayClick();
        _panelScore.ButtonGarage.onClick.RemoveAllListeners();

        await _globalUIHandler.Cover(_valuesPanelHandler.BackgroundDurationFade, _cancellationTokenSource.Token);
        if (!await _sceneSwitch.LoadGarage())
        {
            _panelScore.ButtonGarage.onClick.AddListener(DeactivateScorePanelAndLoadGarage);
            await _globalUIHandler.Reveal(_valuesPanelHandler.BackgroundDurationFade, _cancellationTokenSource.Token);
        }
    }

    private UniTask WhenAll(params UniTask[] tasks)
    {
        UniTask whenAll = UniTask.WhenAll(tasks);
        return whenAll;
    }

    private void SubscribePausePanelButtons()
    {
        _pausePanelButtonsHandler.ButtonClose.onClick.AddListener(DeactivatePausePanel);
        _pausePanelButtonsHandler.ButtonRestart.onClick.AddListener(DeactivatePausePanelAndRestart);
        _pausePanelButtonsHandler.ButtonGarage.onClick.AddListener(DeactivatePausePanelAndLoadGarage);
        _pausePanelButtonsHandler.ButtonMusic.onClick.AddListener(() =>
        {
            _audioClickAudioHandler.PlayClick();
            _audioSettingSwitch.MusicSwitch();
        });
        _pausePanelButtonsHandler.ButtonSound.onClick.AddListener(() =>
        {
            _audioSettingSwitch.SoundSwitch();
            _audioClickAudioHandler.PlayClick();
        });
    }

    private void ButtonsPausePanelUnsubscribe()
    {
        _pausePanelButtonsHandler.Unsubscribe();
    }
}
