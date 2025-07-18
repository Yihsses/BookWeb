/**
 * 表單驗證 可將容器內的kendo物件做驗證
 * @param {jQuery} input - 傳入 表單的 input 物件(傳址
 * @param {string} name - 傳入 datepicker的name
 */
function checkformvalid(input, name) {
    if (input.val() == '') {
        input.data("msg", "不可空白"); //在這個 input 元素上儲存一個名為 "msg" 的自訂資料
        return false
    }
    if (input.val().startsWith(" ")) {
        input.data("msg", "開頭不可有空白");
        return false
    }
    if (input.val().endsWith(" ")) {
        input.data("msg", "後面不可有空白");
        return false
    }

    if (input.is("[data-role=datepicker]")) {
        if (input.is("[name = " + name + ']') && input.val() != "") {
            input.data("msg", "日期格式錯誤格式為yyyy/MM/dd");
            if (input.data("kendoDatePicker").value() == null) {//日期判斷丟給kendo判斷是不是null
                return false; 
            } else {
                if (new Date(input.val()) > new Date()) {
                    input.data("msg", "日期不可超過今天");
                    return false
                }
                return input.data("kendoDatePicker").value(); //日期判斷丟給kendo判斷是不是null
            }
        }
    }
    return true;
}



/**
 * 找出最大有效BookId
 * 
 *  @returns {number} 
 */
function findValidBookId() { //不處理跳號找出目前最大的BookID 符合唯一性 以及這樣就可以知道他是第幾本書加進來的 得知時間序
    // var latestData = JSON.parse(localStorage.getItem("bookData")) || [];
    var bookIdArray = BOOK_METADATA.map(function (book) {
        return book.BookId;
    });
    var maxnumber = -1

    for (let i = 0; i < bookIdArray.length; i++) { //比較看哪一個數字最大當作我後續新增的BOOK ID
        if (bookIdArray[i] > maxnumber) {
            maxnumber = bookIdArray[i]
        }
    }
    maxnumber += 1

    return maxnumber
}
