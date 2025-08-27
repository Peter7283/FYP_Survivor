using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ExpBar : MonoBehaviour
{
    [SerializeField] private Image _ExpBarFillImage;
    [SerializeField] private Image _ExpBarTrailingFillImage;
    [SerializeField] private float _FillDelay = 0.25f;
    [SerializeField] private float _TrailDelay = 0.3f;
    

    private float _expCap = 5;
    private float _currentExp = 0;

    private void Awake()
    {
        _ExpBarFillImage.fillAmount = 0f;
        _ExpBarTrailingFillImage.fillAmount = 0f;
    }

    public void UpdateExpUI(float expcap, float currentexp)
    {
        _expCap = expcap;
        _currentExp = currentexp;

        float ratio = _currentExp / _expCap;

        Sequence seq = DOTween.Sequence();
        seq.Append(_ExpBarTrailingFillImage.DOFillAmount(ratio, _FillDelay)).SetEase(Ease.InOutSine);
        seq.AppendInterval(_TrailDelay);
        seq.Append(_ExpBarFillImage.DOFillAmount(ratio, _FillDelay + 0.1f)).SetEase(Ease.InOutSine);

        seq.Play();
    }
}
