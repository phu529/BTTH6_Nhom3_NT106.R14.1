using KhoHang.Shared.DTOs;
using KhoHang.Shared.Protocol;
using KhoHang.Shared.Logic;

// Tạo giao dịch xuất 5 sản phẩm
var stockEvent = new StockDeltaEvent
{
    EventID = Guid.NewGuid(),
    SKU = "SKU-100",
    Delta = -5
};

// Đóng gói thông điệp
var message = JsonConfig.CreateMessage(MessageType.StockDelta, stockEvent.EventID, "CLIENT-A", stockEvent);

// Chuyển thành JSON
string json = JsonConfig.Serialize(message);

Console.WriteLine("JSON gửi đi:");
Console.WriteLine(json);

// Giả lập Server nhận JSON
var received = JsonConfig.Deserialize(json);

if (received == null)
{
    throw new Exception("Không đọc được Message.");
}

// Lấy dữ liệu giao dịch
var data = JsonConfig.GetPayload<StockDeltaEvent>(received);

if (data == null)
{
    throw new Exception("Không đọc được StockDeltaEvent.");
}

Console.WriteLine("\nDữ liệu nhận được:");
Console.WriteLine($"SKU: {data.SKU}");
Console.WriteLine($"Delta: {data.Delta}");

// Kiểm tra dữ liệu không thay đổi
if (data.EventID == stockEvent.EventID && data.SKU == stockEvent.SKU && data.Delta == stockEvent.Delta)
{
    Console.WriteLine("PASS: Shared JSON hoạt động đúng!");
}
else
{
    Console.WriteLine("FAIL: Dữ liệu bị sai!");
}
int stock = 45;

stock = StockDeltaLogic.ApplyDelta(stock, -3);
stock = StockDeltaLogic.ApplyDelta(stock, -5);

Console.WriteLine($"Tồn kho cuối: {stock}");

Console.WriteLine(
    stock == 37 ? "PASS D3 Logic" : "FAIL D3 Logic"
);
Console.WriteLine("\n=== TEST D4: VERSION ===");

// Trường hợp 1: Hai phiên bản giống nhau
bool test1 = RenameProductLogic.CanRename(2, 2);

Console.WriteLine(test1 ? "PASS: Version khớp, cho phép đổi tên." : "FAIL: Version khớp nhưng bị từ chối."
);

// Trường hợp 2: Hai phiên bản khác nhau
bool test2 = RenameProductLogic.CanRename(2, 3);

Console.WriteLine(!test2 ? "PASS: Phát hiện xung đột Version." : "FAIL: Không phát hiện xung đột."
);
Console.WriteLine("\n=== TEST D4: CONFLICT ===");

var serverProduct = new ProductDto
{
    SKU = "SKU-100",
    Name = "Bút bi Thiên Long",
    Stock = 45,
    Version = 3
};

var renameRequest = new RenameProductEvent
{
    EventID = Guid.NewGuid(),
    SKU = "SKU-100",
    NewName = "Bút bi xanh",
    BaseVersion = 2
};

var conflict = ConflictDetectionLogic.DetectConflict(
    renameRequest,
    serverProduct,
    1
);

if (conflict != null &&
    conflict.ClientName == "Bút bi xanh" &&
    conflict.ServerName == "Bút bi Thiên Long" &&
    conflict.ServerVersion == 3)
{
    Console.WriteLine("PASS: Phát hiện xung đột đổi tên!");

    Console.WriteLine($"Tên Client: {conflict.ClientName}");
    Console.WriteLine($"Tên Server: {conflict.ServerName}");
}
else
{
    Console.WriteLine("FAIL: Không phát hiện đúng xung đột.");
}