using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Task;

namespace tech_md_back.BusinessLogic.Core.Task
{
    public class TaskActions
    {
        protected readonly IRepository<TaskEntity> _repository;
        protected readonly IMapper _mapper;

        public TaskActions(IRepository<TaskEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<TaskResponseData>> ExecuteGetAllAsyncAction()
        {
            var tasks = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TaskResponseData>>(tasks);
        }

        protected async Task<TaskResponseData?> ExecuteGetByIdAsyncAction(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            return task == null ? null : _mapper.Map<TaskResponseData>(task);
        }

        protected async Task<TaskResponseData> ExecuteCreateAsyncAction(TaskCreateData data)
        {
            var task = _mapper.Map<TaskEntity>(data);
            var created = await _repository.CreateAsync(task);
            return _mapper.Map<TaskResponseData>(created);
        }

        protected async Task<TaskResponseData?> ExecuteUpdateAsyncAction(int id, TaskUpdateData data)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return null;

            if (data.Title != null) task.Title = data.Title;
            if (data.Description != null) task.Description = data.Description;
            if (data.Difficulty != null) task.Difficulty = Enum.Parse<Difficulty>(data.Difficulty, true);
            if (data.Category != null) task.Category = data.Category;
            if (data.Tags != null) task.Tags = data.Tags;
            if (data.CompanyName != null) task.CompanyName = data.CompanyName;
            if (data.Position != null) task.Position = data.Position;
            if (data.Examples != null) task.Examples = data.Examples;
            if (data.Constraints != null) task.Constraints = data.Constraints;
            if (data.SolvedCount != null) task.SolvedCount = data.SolvedCount.Value;
            if (data.Language != null) task.Language = data.Language;
            if (data.FunctionName != null) task.FunctionName = data.FunctionName;
            if (data.DefaultCode != null) task.DefaultCode = data.DefaultCode;
            if (data.TestCases != null) task.TestCases = data.TestCases;

            var updated = await _repository.UpdateAsync(task);
            return _mapper.Map<TaskResponseData>(updated);
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
