using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screens.Menu
{
    public class TabView : MonoBehaviour
    {
        [SerializeField] private Color _defaultColor;
        [SerializeField] private Color _selectedColor;
        
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Toggle _toggle;

        public event Action OnTrigger;

        private void Awake()
        {
            _toggle.onValueChanged.AddListener(OnToggleValueChanged);
        }
        
        private void OnToggleValueChanged(bool isOn)
        {
            _label.DOColor(isOn ? _selectedColor : _defaultColor, 0.3f);
            
            if (isOn)
            {
                OnTrigger?.Invoke();
            }
        }

        public void SetToggleGroup(ToggleGroup group)
        {
            _toggle.group = group;
        }

        public void SetLabel(string text)
        {
            _label.text = text;
        }
    }
}