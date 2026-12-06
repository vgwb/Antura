using System;
using System.Collections;
using Antura.Audio;
using Antura.Core;
using Antura.Database;
using Antura.Language;
using UnityEngine;
using UnityEngine.UI;

namespace Antura.UI
{
    public class SelectLearningContentButton : MonoBehaviour
    {
        public TextRender Title;
        public UIButton button;
        public Image BookImage;
        public Image iconImage;
        public Image Flag;

        public TextRender LevelLabel;

        private ContentConfig Content;
        public SelectLearningContentPanel parentPanel;

        private LearningContentID contentId;
        public LearningContentID ContentId => contentId;

        public void Setup(ContentConfig editionConfig)
        {
            Content = editionConfig;
            this.contentId = editionConfig.ContentID;

            iconImage.sprite = editionConfig.TransitionLogo;

            if (TryGetLocKey(out var locKey))
            {
                Title.SetOverridenLanguageText(parentPanel.SelectedNativeCode, locKey);
            }
            else
            {
                // missing loc key: raw title
                Debug.LogWarning($"[SelectLearningContentButton] Missing LocalizationDataId '{LocKeyText}' for content {editionConfig.ContentID}");
                Title.SetText(editionConfig.Title);
            }

            Flag.sprite = editionConfig.LearningLanguageConfig.FlagIcon;

            if (editionConfig.LearnMethod.ShowFlag)
            {
                Flag.gameObject.SetActive(false);
                // BookImage.color = new Color(255f / 253f, 255f / 182, 255f / 182);
            }
            else
            {
                Flag.gameObject.SetActive(true);
                // BookImage.color = Color.white;
            }

            // Load the data tied to this, if exists
            var contentID = editionConfig.ContentID;
            var data = AppManager.I.DB.GetContentProfileData(contentID);

            string LevelText = "";
            if (data != null)
            {
                if (AppManager.VERBOSE_INVERSION)
                    Debug.LogError($"[Inversion] Loaded MAX JP for {contentID} as {data.MaxStage}-{data.MaxLearningBlock}-{data.MaxPlaySession}");

                if (editionConfig.LearnMethod.Method != LearnMethod.DiscoverCountry)
                {
                    LevelText = $"{data.MaxStage}-{data.MaxLearningBlock}-{data.MaxPlaySession}";
                }
            }
            else
            {
                if (AppManager.VERBOSE_INVERSION)
                    Debug.LogError($"[Inversion] No data for {contentID}, using initial JP");
                // LevelText = JourneyPosition.InitialJourneyPosition.ToDisplayedString(withPlaySession:true);
            }

            LevelLabel.text = LevelText;
        }

        private string LocKeyText => Content.LearnMethod.Method == LearnMethod.DiscoverCountry
            ? Content.Title
            : Content.LearnMethod.LearningContentButtonKey(Content.LearningLanguage);

        public LocalizationDataId LocKey => Enum.Parse<LocalizationDataId>(LocKeyText, true);

        public bool TryGetLocKey(out LocalizationDataId locKey) => Enum.TryParse(LocKeyText, true, out locKey);

        public void OnClick()
        {
            parentPanel.SelectedButton = this;
            parentPanel.ConfirmSelection(contentId);
        }

        public void SetUnselected()
        {
            button.Bt.interactable = true;
        }
        public void SetSelected()
        {
            button.Bt.interactable = false;
        }
    }
}
