using shared.Models;

namespace shared.Services
{
    public interface ISqlService
    {
        void UpdateAssetUrl(BatchAsset asset);

        List<Lesson> GetLessonVideos();

        List<string> GetLessonsAssetsIds();
    }
}