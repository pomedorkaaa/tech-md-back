using AutoMapper;
using System.Collections.Generic;
using tech_md_back.BusinessLogic.Core.Task;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Task;

namespace tech_md_back.BusinessLogic.Functions.Task
{
    public class TaskFlow : TaskActions, ITaskAction
    {
        public TaskFlow(IRepository<TaskEntity> repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async System.Threading.Tasks.Task<IEnumerable<TaskResponseData>> GetAllAsyncAction()
        {
            return await ExecuteGetAllAsyncAction();
        }

        public async System.Threading.Tasks.Task<TaskResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async System.Threading.Tasks.Task<TaskResponseData> CreateAsyncAction(TaskCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async System.Threading.Tasks.Task<TaskResponseData?> UpdateAsyncAction(int id, TaskUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async System.Threading.Tasks.Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
