using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Connect.Core
{
    public class GameplayManager : MonoBehaviour
    {
        #region START_METHODS

        #region START_VARIABLES

        public static GameplayManager Instance;

        [HideInInspector] public bool hasGameFinished;

        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private GameObject _winText;
        [SerializeField] private SpriteRenderer _clickHighlight;

        private void Awake()
        {
            Instance = this;
            hasGameFinished = false;
            _winText.SetActive(false);
            _titleText.gameObject.SetActive(true);
            _clickHighlight.gameObject.SetActive(false);
            _titleText.text = GameManager.Instance.StageName + " - " + GameManager.Instance.CurrentLevel;

            SpawnBoard();
            SpawnNodes();
        }

        #endregion

        #region BOARD_SPAWN

        private void SpawnBoard()
        {
           
        }

        #endregion

        #region NODE_SPAWN

        private void SpawnNodes()
        {
            
        }

        #endregion

        #endregion

        #region UPDATE_METHODS



        #endregion

        #region WIN_CONDITION



        #endregion

        #region BUTTON_FUNCTIONS

        public void ClickedBack()
        {
            GameManager.Instance.GoToMainMenu();
        }

        public void ClickedRestart()
        {
            GameManager.Instance.GoToGameplay();
        }

        public void CLickedNextLevel()
        {
            if(!hasGameFinished) return;

            GameManager.Instance.GoToGameplay();
        }

        #endregion
    }
}
