using System;
using System.Collections.Generic;

namespace PresidentSimulator.Controls
{
    public sealed class KeyLayout
    {
        private readonly Dictionary<string, string> _paths = new();

        private KeyLayout()
        {
        }

        public static KeyLayout Defaults()
        {
            var layout = new KeyLayout();
            foreach (var binding in ControlCatalog.All)
                layout._paths[binding.Id] = binding.DefaultPath;
            return layout;
        }

        public static bool Same(string left, string right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

        public string PathOf(ControlBinding binding) => _paths[binding.Id];

        public string PathOf(ControlAction action) => PathOf(ControlCatalog.Primary(action));

        public bool IsDefault(ControlAction action)
        {
            var binding = ControlCatalog.Primary(action);
            return Same(PathOf(binding), binding.DefaultPath);
        }

        public void Set(ControlBinding binding, string path) => _paths[binding.Id] = path ?? string.Empty;

        public KeyAssignment Assign(ControlAction action, string path)
        {
            var target = ControlCatalog.Primary(action);
            if (!target.Rebindable || string.IsNullOrEmpty(path))
                return new KeyAssignment(KeyAssignStatus.Rejected, action, PathOf(target));

            var current = PathOf(target);
            if (Same(current, path))
                return new KeyAssignment(KeyAssignStatus.Unchanged, action, current);

            var holder = Holder(target, path);
            if (holder == null)
            {
                Set(target, path);
                return new KeyAssignment(KeyAssignStatus.Assigned, action, current);
            }

            if (!holder.Rebindable)
                return new KeyAssignment(KeyAssignStatus.Rejected, holder.Action, path);

            Set(target, path);
            Set(holder, current);
            if (Conflicts().Count == 0)
                return new KeyAssignment(KeyAssignStatus.Swapped, holder.Action, current);

            Set(holder, path);
            Set(target, current);
            return new KeyAssignment(KeyAssignStatus.Rejected, holder.Action, path);
        }

        public List<(ControlBinding First, ControlBinding Second)> Conflicts()
        {
            var conflicts = new List<(ControlBinding, ControlBinding)>();
            var all = ControlCatalog.All;
            for (var i = 0; i < all.Count; i++)
            {
                for (var j = i + 1; j < all.Count; j++)
                {
                    if (all[i].Action != all[j].Action && all[i].Overlaps(all[j]) && Same(PathOf(all[i]), PathOf(all[j])))
                        conflicts.Add((all[i], all[j]));
                }
            }

            return conflicts;
        }

        private ControlBinding Holder(ControlBinding target, string path)
        {
            foreach (var binding in ControlCatalog.All)
            {
                if (binding.Action != target.Action && binding.Overlaps(target) && Same(PathOf(binding), path))
                    return binding;
            }

            return null;
        }
    }
}
