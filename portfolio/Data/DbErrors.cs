using Npgsql;

namespace portfolio.Data;

public static class DbErrors
{
    public static string Describe(PostgresException ex) => ex.SqlState switch
    {
        // 23505: unique value
        PostgresErrorCodes.UniqueViolation => ex.ConstraintName switch
        {
            "uq_course_code" => "That course code is already used. Choose a different code.",
            "uq_image_per_project" => "The same image URL appears more than once for this project. Nothing was saved.",
            _ => "That value already exists."
        },

        // 23503: foreign key
        PostgresErrorCodes.ForeignKeyViolation =>
            "This record is linked to other records, so the action is not allowed " +
            "(for example, a course that still has projects cannot be deleted).",

        // 23514: check
        PostgresErrorCodes.CheckViolation => ex.ConstraintName switch
        {
            "ck_course_units" => "Units must be between 1 and 6.",
            "ck_image_url" => "Image URLs must start with http:// or https://.",
            _ => "A value broke a rule in the database."
        },

        _ => "A database error occurred. Please try again."
    };
}