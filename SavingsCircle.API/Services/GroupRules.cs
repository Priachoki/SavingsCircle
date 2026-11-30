using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;

namespace SavingsCircle.API.Services
{
    public static class GroupRules
    {
        public static void EnsureOpen(SavingsGroup group, string action)
        {
            if(group.Status != GroupStatus.Open)
            {
                throw new ConflictException($"This group has already started, so you can not {action}.");
            }
        }
    }
}
