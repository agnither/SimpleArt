using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Utils
{
    public class SpriteLoader : MonoBehaviour
    {
        private Queue<LoadQueueItem> _queue = new();
        private LoadQueueItem _current;
        
        public void Load(string url, Action<Sprite> callback)
        {
            var item = new LoadQueueItem(url, callback);
            
            if (_current == null)
            {
                Load(item);
            }
            else
            {
                _queue.Enqueue(item);
            }
        }

        private void Load(LoadQueueItem item)
        {
            _current = item;
            StartCoroutine(Download());
        }

        private void Next()
        {
            if (_queue.Count > 0)
            {
                Load(_queue.Dequeue());
            }
        }
        
        private IEnumerator Download()
        {
            if (_current == null) yield break;
            
            UnityWebRequest request = UnityWebRequestTexture.GetTexture(_current.Url);
        
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to download image: " + request.error);
            }
            else
            {
                var texture = DownloadHandlerTexture.GetContent(request);
                var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                _current.Callback(sprite);
            }

            _current = null;
            Next();
        }
    }

    public class LoadQueueItem
    {
        public string Url;
        public Action<Sprite> Callback;

        public LoadQueueItem(string url, Action<Sprite> callback)
        {
            Url = url;
            Callback = callback;
        }
    }
}