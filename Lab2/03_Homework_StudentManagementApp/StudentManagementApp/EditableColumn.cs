using System;

namespace StudentManagementApp
{
    public enum FieldType { Text, Integer, Decimal, Date }

    /// <summary>
    /// Describes one editable column so that GenericEditForm can build an
    /// input control for it at run time and CrudFormBase can build the
    /// INSERT / UPDATE parameters.
    /// </summary>
    public class EditableColumn
    {
        public string ColumnName { get; }
        public string DisplayName { get; }
        public FieldType Type { get; }
        public object DefaultValue { get; }

        public EditableColumn(string columnName, string displayName, FieldType type, object defaultValue = null)
        {
            ColumnName = columnName;
            DisplayName = displayName;
            Type = type;
            DefaultValue = defaultValue;
        }
    }
}
