using GymManagement.PL.Cmmon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Interfaces
{
    public interface IAttachmentService
    {
        //upload, get, delete
        public Task<Result<string?>> UploadAsync(Stream  fileStream,string fileName, string folderName, CancellationToken ct = default);
        public (Stream stream, string contentType)? GetFile(string fileName, string folderName);
        public Task<Result<bool>> DeleteAsync(string fileName, string folderName, CancellationToken ct = default);

    }
}
