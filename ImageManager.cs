using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MyNamespace
{
    public class ImageManager : MonoBehaviour
    {
        [SerializeField] Sprite _Chara1;
        [SerializeField] Sprite _Chara2;
        [SerializeField] GameObject _leftChara;
        [SerializeField] GameObject _rightChara;
        [SerializeField] GameObject _CharachterObject;
        [SerializeField] GameObject _imagePrefab;

        Dictionary<string, Sprite> _CharactersSprites;
        Dictionary<string, GameObject> _CharacterParentObject;
        Dictionary<string, GameObject> _CharactersSpriteObject;

        void Awake()
        {
            _CharactersSprites = new Dictionary<string, Sprite>();
            _CharactersSprites.Add("Chara1", _Chara1);
            _CharactersSprites.Add("Chara2", _Chara2);

            _CharacterParentObject = new Dictionary<string, GameObject>();
            _CharacterParentObject.Add("MainChara", _leftChara);
            _CharacterParentObject.Add("SubChara", _rightChara);
            

            _CharactersSpriteObject = new Dictionary<string, GameObject>();
            _CharactersSpriteObject.Add("Charachter", _CharachterObject);
        }

        public void PutImage(string imageName, string parentObjectName, float fadeDuration = 1f)
        {
            Debug.Log("PutImage");
            Sprite image = _CharactersSprites[imageName];
            GameObject parentObject = _CharacterParentObject[parentObjectName];

            
            Transform parent = parentObject.transform;

            // プレハブを生成,itemに_imagePrefab(ImageUI)というinstanceでparentの場所に生成
            GameObject item = Instantiate(_imagePrefab, parent);

            // Get RectTransform Component in item
            RectTransform rectTransform = item.GetComponent<RectTransform>();
            // スプライトを設定
            item.GetComponent<Image>().sprite = image;

            if (imageName == "Chara1")
            {
                //setting location and scale （アンカー基準のlocar）
                rectTransform.anchoredPosition = new Vector2(0, 0); // Canvas内の位置
                rectTransform.sizeDelta = new Vector2(100, 100);
            }
            else
            {
                Debug.Log("Chara2");
                rectTransform.anchoredPosition = new Vector2(-10, 0);
                rectTransform.sizeDelta = new Vector2(100, 100);
            }


            // CanvasGroup is provide fadein effecte
            CanvasGroup canvasGroup = item.GetComponent<CanvasGroup>();
            if(canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                StartCoroutine(FadeIn(canvasGroup, fadeDuration));//コルーチンFadeInメソッドの参照
            }
            // 管理用に登録
            _CharactersSpriteObject.Add(imageName, item);

        }

        // Corutine
        private IEnumerator FadeIn(CanvasGroup canvasGroup, float duration)
        {
            float elapesd = 0f;
            while (elapesd < duration)
            {
                elapesd += Time.deltaTime;
                canvasGroup.alpha = Mathf.Clamp01(elapesd / duration);
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }
        public void RemoveImage(string imageName)
        {
            Destroy(_CharactersSpriteObject[imageName]);
        }
    }
}

