function addTableSelectFeature() {
    const selectAllCheckbox = document.querySelector('input[name="SelectAll"]');
    if (selectAllCheckbox !== null) {
        const selectedRows = document.querySelectorAll('input[name="SelectedRecordIds"]');
        const selectedRecordsNumber = document.getElementById('SelectedRecordsNumber');
        const submitBtn = document.getElementById('SubmitSelectedRecords');

        function getCheckedRows() {
            return document.querySelectorAll('input[name="SelectedRecordIds"]:checked').length
        }

        function onRowChange() {
            const checkedRows = getCheckedRows();
            if (checkedRows === 0) {
                selectAllCheckbox.checked = false;
                selectAllCheckbox.indeterminate = false;
            }
            else if (checkedRows < selectedRows.length) {
                selectAllCheckbox.checked = true;
                selectAllCheckbox.indeterminate = true;
            }
            else {
                selectAllCheckbox.checked = true;
                selectAllCheckbox.indeterminate = false;
            }
            selectedRecordsNumber.innerText = checkedRows;
            submitBtn.disabled = checkedRows === 0;
            if (typeof validateRules === "function")
                validateRules();
        }

        submitBtn.disabled = getCheckedRows() === 0;


        selectAllCheckbox.addEventListener('change', function () {
            selectedRows.forEach(function (row) {
                if (!row.disabled) {
                    row.checked = selectAllCheckbox.checked;
                }
            });
            onRowChange();
        });


        selectedRows.forEach(function (row) {
            row.addEventListener('change', onRowChange);
        });
        onRowChange();
    }
}
addTableSelectFeature();
