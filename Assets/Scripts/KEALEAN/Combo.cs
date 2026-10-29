using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace KEALEAN {
    public class Combo : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI tmpEff;
        [SerializeField] private TextMeshProUGUI tmpStam;
        [SerializeField] private TextMeshProUGUI tmpHeart;

        private string _addText;
        private int _count;
        private bool _isEnabled;
        
        public void ClickLung() {
            if (_count >= 3) return;
            _addText += " Lung";
            _count++;
        }

        private IEnumerator ResetCoroutine() {
            _isEnabled = true;
            yield return new WaitForSeconds(1f);
            _addText = "";
            _count = 0;
            _isEnabled = false;
        }

        public void ClickHeart() {
            if (_count >= 3) return;
            _addText += " Heart";
            _count++;
        }

        public void Brain() {
            if (_count >= 3) return;
            _addText += " Brain";
            _count++;
        }

        private void Update() {
            tmpEff.SetText($"effectList:{_addText}");
            if (_count >= 3 && !_isEnabled) {
                StartCoroutine(ResetCoroutine());
            }
        }
    }
}
