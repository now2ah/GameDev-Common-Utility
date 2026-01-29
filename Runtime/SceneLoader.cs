using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

namespace GDC.Utils
{
    public class SceneLoader : MonoSingleton<SceneLoader>
    {
        private CanvasGroup _fadeCanvasGroup;
        private Image _progressBar;
        private float _fadeDuration = 0.5f;

        protected override void Awake()
        {
            base.Awake();
            SetupLoadingUI();
        }

        // 로딩에 필요한 UI를 동적으로 생성합니다.
        private void SetupLoadingUI()
        {
            GameObject canvasObj = new GameObject("LoadingCanvas");
            canvasObj.transform.SetParent(transform);

            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999; // 최상단 배치
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            _fadeCanvasGroup = canvasObj.AddComponent<CanvasGroup>();
            _fadeCanvasGroup.alpha = 0f;
            _fadeCanvasGroup.blocksRaycasts = false;

            // 배경 이미지
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(canvasObj.transform);
            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = Color.black;
            RectTransform bgRect = bgImage.rectTransform;
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            // 프로그레스 바 (선택 사항)
            GameObject barObj = new GameObject("ProgressBar");
            barObj.transform.SetParent(canvasObj.transform);
            _progressBar = barObj.AddComponent<Image>();
            _progressBar.color = Color.white;
            _progressBar.type = Image.Type.Filled;
            _progressBar.fillMethod = Image.FillMethod.Horizontal;
            _progressBar.rectTransform.sizeDelta = new Vector2(400, 20);
            _progressBar.rectTransform.anchoredPosition = new Vector2(0, -300);
        }

        public void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSequence(sceneName));
        }

        private IEnumerator LoadSequence(string sceneName)
        {
            _fadeCanvasGroup.blocksRaycasts = true;

            // 1. 페이드 인 (화면 어두워짐)
            yield return StartCoroutine(Fade(1f));

            // 2. 비동기 씬 로드
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false; // 로딩 완료 후 바로 전환되지 않게 설정

            while (op.progress < 0.9f)
            {
                if (_progressBar != null)
                    _progressBar.fillAmount = op.progress;
                yield return null;
            }

            // 로딩 완료 처리
            if (_progressBar != null) _progressBar.fillAmount = 1f;
            yield return new WaitForSeconds(0.2f); // 최소 대기 시간

            op.allowSceneActivation = true;

            // 3. 페이드 아웃 (화면 밝아짐)
            yield return StartCoroutine(Fade(0f));

            _fadeCanvasGroup.blocksRaycasts = false;
        }

        private IEnumerator Fade(float targetAlpha)
        {
            float speed = 1f / _fadeDuration;
            while (!Mathf.Approximately(_fadeCanvasGroup.alpha, targetAlpha))
            {
                _fadeCanvasGroup.alpha = Mathf.MoveTowards(_fadeCanvasGroup.alpha, targetAlpha, speed * Time.deltaTime);
                yield return null;
            }
        }
    }
}