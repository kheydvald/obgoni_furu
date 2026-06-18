using UnityEngine;
using System.Collections;
using YG;

public class TutorialController : MonoBehaviour
{
    [Header("General Settings")]
    [Tooltip("Duration of the tutorial animation in seconds")]
    public float tutorialDuration = 3f;

    [Header("Mobile Settings")]
    public GameObject mobileTutorialSprite;
    public float mobileMoveDistance = 100f;
    public float mobileMoveSpeed = 2f;

    [Header("PC Settings")]
    public GameObject pcTutorialSprite;
    public float pcScaleMin = 0.8f;
    public float pcScaleMax = 1.2f;
    public float pcScaleSpeed = 2f;

    void Start()
    {
        // Определяем устройство через YG2.envir (доступен сразу)
        bool isMobile = YG2.envir.isMobile || YG2.envir.isTablet;

        if (isMobile)
        {
            mobileTutorialSprite?.SetActive(true);
            pcTutorialSprite?.SetActive(false);
            StartCoroutine(MobileTutorial());
        }
        else
        {
            mobileTutorialSprite?.SetActive(false);
            pcTutorialSprite?.SetActive(true);
            StartCoroutine(PCTutorial());
        }
    }

    private IEnumerator MobileTutorial()
    {
        if (mobileTutorialSprite == null) yield break;

        float elapsed = 0f;
        Vector3 startPos = mobileTutorialSprite.transform.position;
        Vector3 targetPos = startPos + Vector3.right * mobileMoveDistance;

        while (elapsed < tutorialDuration)
        {
            float t = Mathf.PingPong(Time.time * mobileMoveSpeed, 1f);
            mobileTutorialSprite.transform.position = Vector3.Lerp(startPos, targetPos, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        mobileTutorialSprite.SetActive(false);
    }

    private IEnumerator PCTutorial()
    {
        if (pcTutorialSprite == null) yield break;

        float elapsed = 0f;
        Vector3 startScale = Vector3.one * pcScaleMin;
        Vector3 endScale = Vector3.one * pcScaleMax;

        while (elapsed < tutorialDuration)
        {
            float t = Mathf.PingPong(Time.time * pcScaleSpeed, 1f);
            pcTutorialSprite.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        pcTutorialSprite.SetActive(false);
    }
}