/**
 * [共用函式] 建立 Kendo DropDownList 元件，並從後端 API 自動載入資料
 *
 *  用途：
 *   將指定的 HTML 元素（例如 #Borrower）初始化為 Kendo DropDownList，
 *   從指定 API (BookApi/Type) 取得資料，設定對應的顯示欄位與值欄位，
 *   並選擇預設值。
 *
 *  範例用法：
 *   GetDropDownListItem("#Borrower", "請選擇借閱人", "KeeperName", "KeeperID", "GetMemberData", "U001");
 *
 *  傳入參數：
 *   @param {string} object        - 元素選擇器，例如 "#Borrower"
 *   @param {string} OptionLabel   - 下拉選單預設選項的提示文字，例如 "請選擇..."
 *   @param {string} TextFiedId    - 資料來源中要顯示的文字欄位（如 "Name"）
 *   @param {string} ValueId       - 資料來源中對應的值欄位（如 "ID"）
 *   @param {string} Type          - 用於組合 API 路徑的類型名稱，例如 "GetMemberData"
 *   @param {string|number} DataValue - 預設選中的值（可為字串或數字）
 *
 */
function GetDropDownListItem(object, OptionLabel, TextFiedId, ValueId, Type, DataValue) {
    $(object).kendoDropDownList({
        filter: "contains",
        optionLabel: OptionLabel,
        dataTextField: TextFiedId,
        dataValueField: ValueId,
        height: 500,
        dataSource: {
            transport: {
                read: {
                    url: "/api/BookApi/" + Type,
                }
            }
        },
        value: DataValue
    });
}

function IniDatePicker(object) {
    $(object).kendoDatePicker({
        format: "yyyy/MM/dd",
        max: new Date()
    });
}