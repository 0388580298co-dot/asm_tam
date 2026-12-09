# TEST REPORT
**Trạng thái: Chưa chạy.** Chưa có xác nhận dotnet restore/build/test hoặc kết nối SQL Server trong môi trường hiện tại.
Chạy: `dotnet restore EduFlow.sln`, `dotnet test EduFlow.sln --logger "trx;LogFileName=test-results.trx"`.
Ghi nhận bug: ID test case, môi trường, commit, dữ liệu, bước tái hiện, actual, expected, ảnh minh chứng, severity, trạng thái retest. Không đánh dấu Pass nếu chưa chạy.