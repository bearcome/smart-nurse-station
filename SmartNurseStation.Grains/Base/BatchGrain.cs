using Microsoft.Extensions.Options;
using SmartNurseStation.Grains.Options;

namespace SmartNurseStation.Grains.Base
{
    public class BatchGrain<T> : BaseGrain, IBatchGrain<T> where T : class
    {
        private readonly List<T> _insertList;
        private readonly List<T> _updateList;
        private readonly List<T> _deleteList;

        private readonly IOptions<BatchOption> _batchOption;
        public BatchGrain(IOptions<BatchOption> batchOption) : base()
        {
            _batchOption = batchOption;

            _insertList = new List<T>();
            _updateList = new List<T>();
            _deleteList = new List<T>();
        }

        public override Task OnActivateAsync()
        {
            _ = this.RegisterTimer((obj) => { return WriteStateAsync(); }, null, _batchOption.Value.BatchPeriod, _batchOption.Value.BatchPeriod);
            return base.OnActivateAsync();
        }

        /// <summary>
        /// 将全部状态写入数据库
        /// 内部务必使用同步方法   EF异步执行可能出现 多线程问题 导致数据丢失
        /// </summary>
        /// <returns></returns>
        protected Task WriteStateAsync()
        {
            if (_insertList.Count + _updateList.Count + _deleteList.Count > 0)
                _logger.Info($"{typeof(T).Name} InsertBatchSize:{_insertList.Count}\t UpdateBatchSize:{_updateList.Count}\t DeleteBatchSize:{_deleteList.Count}");
            else
                return Task.CompletedTask;


            if (_insertList.Any())
            {
                EFHelper.InsertList(_insertList);
                _insertList.Clear();
            }

            if (_updateList.Any())
            {
                EFHelper.UpdateList(_updateList);
                _updateList.Clear();
            }

            if (_deleteList.Any())
            {
                EFHelper.DeleteList(_deleteList);
                _deleteList.Clear();
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 将状态写入数据库
        /// </summary>
        /// <returns></returns>
        public virtual async Task PushNewState(T newState)
        {
            _insertList.Add(newState);
            if (_insertList.Count > _batchOption.Value.MaxBatchSize)
            {
                await WriteStateAsync();
            }
        }

        public async Task PushNewStateList(IEnumerable<T> newStates)
        {
            if (newStates == null || !newStates.Any())
                return;

            _insertList.AddRange(newStates);
            if (_insertList.Count > _batchOption.Value.MaxBatchSize)
            {
                await WriteStateAsync();
            }
        }

        public async Task PushUpdateState(T updateState)
        {
            _updateList.Add(updateState);
            if (_updateList.Count > _batchOption.Value.MaxBatchSize)
            {
                await WriteStateAsync();
            }
        }

        public async Task PushUpdateStateList(IEnumerable<T> updateStates)
        {
            if (updateStates == null || !updateStates.Any())
                return;

            _updateList.AddRange(updateStates);
            if (_updateList.Count > _batchOption.Value.MaxBatchSize)
            {
                await WriteStateAsync();
            }
        }

        public async Task PushDeleteState(T deleteState)
        {
            _deleteList.Add(deleteState);
            if (_deleteList.Count > _batchOption.Value.MaxBatchSize)
            {
                await WriteStateAsync();
            }
        }

        public async Task PushDeleteStateList(IEnumerable<T> deleteStates)
        {
            if (deleteStates == null || !deleteStates.Any())
                return;

            _deleteList.AddRange(deleteStates);
            if (_deleteList.Count > _batchOption.Value.MaxBatchSize)
            {
                await WriteStateAsync();
            }
        }


        public async Task<T> ExecuteAddRetState(T newState)
        {
            await EFHelper.InsertAsync(newState);
            return newState;
        }
        public async Task ExecuteAddState(T newState)
        {
            await EFHelper.InsertAsync(newState);
        }
        public async Task ExecuteAddStateList(IEnumerable<T> newStates)
        {
            await EFHelper.InsertListAsync(newStates);
        }
        public async Task ExecuteUpdateState(T updateState)
        {
            await EFHelper.UpdateAsync(updateState);
        }
        public async Task ExecuteUpdateStateList(IEnumerable<T> updateStates)
        {
            await EFHelper.UpdateListAsync(updateStates);
        }
        public async Task ExecuteDeleteState(T deleteState)
        {
            await EFHelper.DeleteAsync(deleteState);
        }
        public async Task ExecuteDeleteStateList(IEnumerable<T> deleteStates)
        {
            await EFHelper.DeleteListAsync(deleteStates);
        }
    }
}
