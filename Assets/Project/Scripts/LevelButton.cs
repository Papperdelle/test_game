using Connect.Core;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Connect.Core
{
    public class LevelButton : MonoBehaviour
    {
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private Image _image;
        [SerializeField] private Button _button;
        [SerializeField] private Color _inactiveColor;

        private bool _isLevelUnlocked;
        private int _currentLevel;

        private void Awake()
        {
            _button.onClick.AddListener(ClickedButton);
        }

        private void ClickedButton()
        {
            if (!_isLevelUnlocked)
                return;

            GameManager.Instance.CurrentLevel = _currentLevel;
            GameManager.Instance.GoToGameplay();
        }

        private void OnEnable()
        {
            MainMenuManager.Instance.LevelOpened += LevelOpened;
        }

        private void OnDisable()
        {
            MainMenuManager.Instance.LevelOpened -= LevelOpened;
        }

        private void LevelOpened()
        {
            string gameObjectName = gameObject.name;
            string[] parts = gameObjectName.Split('_');
            _levelText.text = parts[parts.Length - 1];
            _currentLevel = int.Parse(_levelText.text);
            _isLevelUnlocked = GameManager.Instance.IsLevelUnlocked(_currentLevel);

            _image.color = _isLevelUnlocked ? MainMenuManager.Instance.CurrentColor : _inactiveColor;
        }
    }
}
