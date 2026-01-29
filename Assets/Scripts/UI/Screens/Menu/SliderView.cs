using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Screens.Menu
{
    public class SliderView : UIBehaviour
    {
        [SerializeField] private List<LayoutElement> _banners = new();
        [SerializeField] private RectTransform _content;
        [SerializeField] private PaginationView _pagination;
        [SerializeField] private float _autoscrollDelay = 5f;
        [SerializeField] private float _autoscrollDuration = 0.3f;
    
        private RectTransform _rectTransform;
    
        private float _pageWidth;
    
        private readonly List<SliderCard> _cards = new();

        private float _lastAnchor;

        private Coroutine _autoscrollCoro;

        protected override void Awake()
        {
            base.Awake();

            foreach (var card in _banners)
            {
                AddCard(card);
            }
        }

        public void AddCard(LayoutElement prefab)
        {
            var card = Instantiate(prefab, _content);
            _cards.Add(new SliderCard(_cards.Count, card));
            if (_pagination)
            {
                _pagination.AddPages(1);
            }
        }

        protected override void OnRectTransformDimensionsChange()
        {
            Resize();
        }

        private void Resize()
        {
            if (!_rectTransform)
            {
                _rectTransform = GetComponent<RectTransform>();
            }
            _pageWidth = _rectTransform.rect.width;
        
            _content.anchoredPosition = _content.childCount > 1 ? new Vector2(-_pageWidth, 0) : new Vector2(0, 0);
            EnableAutoScroll();
        }

        protected override void OnEnable()
        {
            Resize();
        }

        protected override void OnDisable()
        {
            DisableAutoScroll();
        }

        public void EnableAutoScroll()
        {
            DisableAutoScroll();

            if (_cards.Count < 2) return;

            Snap();

            _autoscrollCoro = StartCoroutine(AutoScrollCoro());
        }

        public void DisableAutoScroll()
        {
            if (_autoscrollCoro != null)
            {
                StopCoroutine(_autoscrollCoro);
                _autoscrollCoro = null;
            }
        }

        private void Snap()
        {
            var currentAnchor = _content.anchoredPosition.x;
            var delta = currentAnchor - _lastAnchor;
            var absDelta = Math.Abs(delta);
            if (absDelta < 0.25f * _pageWidth)
                DoTransition(_lastAnchor, null);
            else if (_cards.Count == 1) return;
            else if (delta < 0)
                DoTransition(-2 * _pageWidth, () =>
                {
                    var card = _cards[0];
                    _cards.Remove(card);
                    _cards.Add(card);
                    card.Content.transform.SetSiblingIndex(_cards.IndexOf(card));

                    _content.anchoredPosition = new Vector2(-_pageWidth, 0);
                });
            else
                DoTransition(0, () =>
                {
                    var card = _cards[^1];
                    _cards.Remove(card);
                    _cards.Insert(0, card);
                    card.Content.transform.SetSiblingIndex(_cards.IndexOf(card));

                    _content.anchoredPosition = new Vector2(-_pageWidth, 0);
                });
        }

        private void DoTransition(float positionX, Action onComplete)
        {
            if (_pagination)
            {
                _pagination.DisableAll();
            }
        
            _content
                .DOAnchorPosX(positionX, _autoscrollDuration)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                    _lastAnchor = _content.anchoredPosition.x;

                    if (_pagination)
                    {
                        _pagination.SetActive(_cards[1].Index);
                    }
                });
        }

        private IEnumerator AutoScrollCoro()
        {
            while (true)
            {
                yield return new WaitForSeconds(_autoscrollDelay);

                DoTransition(-2 * _pageWidth, () =>
                {
                    var card = _cards[0];
                    _cards.Remove(card);
                    _cards.Add(card);
                    card.Content.transform.SetSiblingIndex(_cards.IndexOf(card));

                    _content.anchoredPosition = new Vector2(-_pageWidth, 0);
                });
            }
        }
    }

    public class SliderCard
    {
        public int Index { get; private set; }
        public LayoutElement Content { get; private set; }

        public SliderCard(int index, LayoutElement content)
        {
            Index = index;
            Content = content;
        }
    }
}