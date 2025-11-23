using CouncilSpending.Domain.Common;

namespace CouncilSpending.Domain.Entities;

public class CouncilSchema : Entity
{
    public int CouncilId { get; private set; }
    public string ColumnName { get; private set; }
    public string DisplayName { get; private set; }
    public string ColumnType { get; private set; }
    public bool IsVendorField { get; private set; }
    public bool IsAmountField { get; private set; }
    public bool IsDateField { get; private set; }
    public bool IsCategoryField { get; private set; }
    public bool IsPurposeField { get; private set; } 

    // Navigation property
    public Council Council { get; private set; } = null!;

    private CouncilSchema()
    {
        ColumnName = string.Empty;
        DisplayName = string.Empty;
        ColumnType = string.Empty;
    }

    private CouncilSchema(
        int councilId,
        string columnName,
        string displayName,
        string columnType,
        bool isVendorField,
        bool isAmountField,
        bool isDateField,
        bool isCategoryField,
        bool isPurposeField) 
    {
        CouncilId = councilId;
        ColumnName = columnName;
        DisplayName = displayName;
        ColumnType = columnType;
        IsVendorField = isVendorField;
        IsAmountField = isAmountField;
        IsDateField = isDateField;
        IsCategoryField = isCategoryField;
        IsPurposeField = isPurposeField;
    }

    public static CouncilSchema Create(
        int councilId,
        string columnName,
        string displayName,
        string columnType,
        bool isVendorField = false,
        bool isAmountField = false,
        bool isDateField = false,
        bool isCategoryField = false,
        bool isPurposeField = false)
    {
        if (string.IsNullOrWhiteSpace(columnName))
            throw new ArgumentException("Column name cannot be empty", nameof(columnName));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name cannot be empty", nameof(displayName));

        return new CouncilSchema(
            councilId,
            columnName,
            displayName,
            columnType,
            isVendorField,
            isAmountField,
            isDateField,
            isCategoryField,
            isPurposeField);
    }


        public void Update(
        string displayName,
        string columnType,
        bool isVendorField,
        bool isAmountField,
        bool isDateField,
        bool isCategoryField,
        bool isPurposeField)
    {
        DisplayName = displayName;
        ColumnType = columnType;
        IsVendorField = isVendorField;
        IsAmountField = isAmountField;
        IsDateField = isDateField;
        IsCategoryField = isCategoryField;
        IsPurposeField = isPurposeField;
        UpdatedAt = DateTime.UtcNow;
    }
}