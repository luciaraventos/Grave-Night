using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraveNight.UI
{
    /// <summary>Muestra el texto de una nota (el post-it).</summary>
    public class NotePanel : ModalPanel
    {
        [SerializeField] private TMP_Text noteText;
        [SerializeField] private Button closeButton;

        private void Start()
        {
            closeButton.onClick.AddListener(Hide);
        }

        public void Open(string text)
        {
            noteText.text = text;
            Show();
        }
    }
}
