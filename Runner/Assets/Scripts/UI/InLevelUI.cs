using System;
using System.Collections;
using Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class InLevelUI : MonoBehaviour
    {
        [SerializeField] private Text _points;
        private PlayerMove _player;
        private bool IsPlay;
        private int _countPoint = 0;

        private void Awake()
        {
            _player = FindAnyObjectByType<PlayerMove>();
        }

        private void Start()
        {
            StartCoroutine(CountPoints());
        }

        private IEnumerator CountPoints()
        {
            while (IsPlay)
            {
                yield return new WaitForSeconds(1f);
                _countPoint++;
                _points.text = _countPoint.ToString();   
            }
        }

        public void StopLevel()
        {
            IsPlay = false;
            StopCoroutine(CountPoints());
            _player.StopGame();
        }
        
        public void ContinueLevel()
        {
            IsPlay = true;
            StartCoroutine(CountPoints());
            _player.ContinueGame();
        }
    }
}
