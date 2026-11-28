using GraveNight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraveNight.UI
{
    /// <summary>Panel para escribir el código del candado. Solo conoce ICodeReceiver.</summary>
    public class CodeEntryPanel : ModalPanel
    {
        [SerializeField] private TMP_InputField codeInput;
        [SerializeField] private Button submitButton;
        [SerializeField] private Button closeButton;

        private ICodeReceiver receiver;

        private void Start()
        {
            submitButton.onClick.AddListener(Submit);
            closeButton.onClick.AddListener(Hide);
        }

        public void Open(ICodeReceiver target)
        {
            receiver = target;
            codeInput.characterLimit = target.CodeLength;
            codeInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            codeInput.text = string.Empty;
            Show();
            codeInput.ActivateInputField();
        }

        private void Submit()
        {
            if (receiver == null) return;
            if (receiver.TrySubmitCode(codeInput.text)) Hide();
            else codeInput.text = string.Empty;
        }
    }
}
