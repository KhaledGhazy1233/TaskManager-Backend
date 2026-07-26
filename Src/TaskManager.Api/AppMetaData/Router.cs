namespace TaskManager.Api.AppMetaData
{
    public static class Router
    {
        public const string Root = "/api";
        public const string Version = "v1";
        public const string Rule = $"{Root}/{Version}";

        public static class Project
        {
            public const string Prefix = $"{Rule}/Projects";

            public const string ListProject = Prefix;
            public const string CreateProject = Prefix + "/Create";
            public const string UpdateProject = Prefix + "/Update/{id:guid}";
            public const string GetByIdProject = Prefix + "/{id:guid}";
            public const string DeleteProject = Prefix + "/{id:guid}";
        }

        public static class TaskItem
        {
            public const string Prefix = $"{Rule}/Tasks";

            public const string ListTask = Prefix;
            public const string CreateTask = Prefix + "/Create";
            public const string UpdateTask = Prefix + "/Update/{id:guid}";
            public const string GetByIdTask = Prefix + "/{id:guid}";
            public const string DeleteTask = Prefix + "/{id:guid}";
            public const string GetByProjectId = Prefix + "/project/{projectId:guid}";
            public const string GetByStatus = Prefix + "/status/{status}";
            public const string UpdateToggleStatus = Prefix + "/UpdateToggleStatus/{id:guid}";
        }
    }
}
