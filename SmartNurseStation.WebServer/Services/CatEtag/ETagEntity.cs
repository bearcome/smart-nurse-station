using eTag.SDK.Core.Entity;

namespace SmartNurseStation.WebServer.Services.CatEtag
{
    public class ETagEntity:IDisposable
    {
        private bool _disposedValue;

        public ETagEntity(TagEntity tagEntity, string stationId)
        {
            TagEntity = tagEntity;
            StationId = stationId;
        }
        public TagEntity TagEntity { get; set; }
        public string StationId { get; set; }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    TagEntity.Dispose();
                }

                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
