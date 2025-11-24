using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Dropbox.Api;
using Dropbox.Api.Files;
namespace WebBanGiay.Models
{
    public class DropboxHelper
    {
        private string accessToken;

        public DropboxHelper(string token)
        {
            accessToken = token;
        }

        public async Task<string> UploadFile(Stream fileStream, string nameFile)
        {
            using (var dbx = new DropboxClient(accessToken))
            {
                nameFile = Path.GetFileName(nameFile);
                nameFile = nameFile.Replace("\\", "_").Replace(":", "_");
                string dropboxPath = "/" + nameFile;
                await dbx.Files.UploadAsync(
                    path: dropboxPath,
                    mode: WriteMode.Overwrite.Instance,
                    body: fileStream);

                try
                {
                    var sharedLink = await dbx.Sharing.CreateSharedLinkWithSettingsAsync(dropboxPath);
                    return sharedLink.Url.Replace("dl=0", "raw=1");
                }
                catch (Dropbox.Api.ApiException<Dropbox.Api.Sharing.CreateSharedLinkWithSettingsError> ex)
                {
                    if (ex.ErrorResponse.IsSharedLinkAlreadyExists)
                    {
                        var list = await dbx.Sharing.ListSharedLinksAsync(dropboxPath);
                        var existingLink = list.Links.FirstOrDefault();
                        if (existingLink != null)
                            return existingLink.Url.Replace("dl=0", "raw=1");
                    }
                    throw; 
                }
            }
        }
    }
}