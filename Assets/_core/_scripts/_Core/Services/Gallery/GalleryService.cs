using System;
using UnityEngine;

namespace Antura.Core.Services.Gallery
{
    public class GalleryService
    {
        public GalleryService()
        {
            DetectWriteAccess();
        }

        public bool HasWriteAccess;

        public void DetectWriteAccess()
        {
            // NativeGallery 1.9+: permission is requested on save
            HasWriteAccess = true;
        }

        public bool SaveScreenshot(Texture2D texture)
        {
            bool saveSuccess = false;
            NativeGallery.SaveImageToGallery(texture, "Antura", "AnturaSpace" + (Time.time / 1000) + ".png", (success, path) =>
            {
                saveSuccess = success;
                if (!success)
                    Debug.LogWarning("SaveScreenshot failed: " + path);
            });
            return saveSuccess;

            //if (HasWriteAccess) {
            //    // TODO need better way to generate incremental / unique images filenames

            //    NativeGallery.SaveImageToGallery(texture, "Antura", "AnturaSpace" + (Time.time / 1000) + ".png");
            //}
        }

    }
}
