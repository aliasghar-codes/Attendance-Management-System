const FindStudentsForm = document.querySelector("#filter-students");
const attendanceSection = document.querySelector("#attendance-section");
const attendanceForm = document.querySelector("#attendance-form");
const attendanceReportForm = document.querySelector("#filter-attendance-data");
const attendanceReportTable = document.querySelector("#attendance-report-table");

FindStudentsForm?.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(FindStudentsForm);

    fetch('/api/Attendance/FindStudents', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                FindStudentsForm.reset();

                const tableBody = document.querySelector('.styled-table tbody');
                attendanceSection.style.display = "block";
                tableBody.innerHTML = '';

                data.forEach((obj, index) => {
                    const tr = document.createElement('tr');

                    const tdSNo = document.createElement('td');
                    const inputSNo = document.createElement('input');
                    inputSNo.type = 'text';
                    inputSNo.value = index + 1;
                    inputSNo.readOnly = true;
                    inputSNo.style.border = 'none';
                    inputSNo.style.background = 'transparent';
                    tdSNo.appendChild(inputSNo);
                    tr.appendChild(tdSNo);

                    const tdName = document.createElement('td');
                    const inputName = document.createElement('input');
                    inputName.type = 'text';
                    inputName.name = `Name[${index}]`;
                    inputName.value = obj.name;
                    inputName.readOnly = true;
                    inputName.style.border = 'none';
                    inputName.style.background = 'transparent';
                    tdName.appendChild(inputName);
                    tr.appendChild(tdName);

                    const tdRollNo = document.createElement('td');
                    const inputRollNo = document.createElement('input');
                    inputRollNo.type = 'text';
                    inputRollNo.name = `RollNo[${index}]`;
                    inputRollNo.value = obj.rollNo;
                    inputRollNo.readOnly = true;
                    inputRollNo.style.border = 'none';
                    inputRollNo.style.background = 'transparent';
                    tdRollNo.appendChild(inputRollNo);
                    tr.appendChild(tdRollNo);

                    const tdClass = document.createElement('td');
                    const inputClass = document.createElement('input');
                    inputClass.type = 'text';
                    inputClass.name = `Class[${index}]`;
                    inputClass.value = obj.class;
                    inputClass.readOnly = true;
                    inputClass.style.border = 'none';
                    inputClass.style.background = 'transparent';
                    tdClass.appendChild(inputClass);
                    tr.appendChild(tdClass);

                    const tdSection = document.createElement('td');
                    const inputSection = document.createElement('input');
                    inputSection.type = 'text';
                    inputSection.name = `Section[${index}]`;
                    inputSection.value = obj.section;
                    inputSection.readOnly = true;
                    inputSection.style.border = 'none';
                    inputSection.style.background = 'transparent';
                    tdSection.appendChild(inputSection);
                    tr.appendChild(tdSection);

                    const tdAttendance = document.createElement('td');

                    const hiddenInput = document.createElement('input');
                    hiddenInput.type = 'hidden';
                    hiddenInput.name = `Attendance[${index}]`;
                    hiddenInput.value = 'false';
                    tdAttendance.appendChild(hiddenInput);

                    const inputAttendance = document.createElement('input');
                    inputAttendance.type = 'checkbox';
                    inputAttendance.name = `Attendance[${index}]`;
                    inputAttendance.value = 'true';

                    inputAttendance.onchange = function () {
                        hiddenInput.value = this.checked ? 'true' : 'false';
                    };

                    tdAttendance.appendChild(inputAttendance);
                    tr.appendChild(tdAttendance);

                    tableBody.appendChild(tr);
                });

            } else {
                alert(data.message);
            }
        })
        .catch(error => {
            alert("Error occured");
        });
});

attendanceForm?.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(attendanceForm); console.log(formData)

    fetch('/api/Attendance/MarkAttendance', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                attendanceForm.reset();
                alert("Attendance marked successfully");
                attendanceSection.style.display = "none";
            } else {
                alert(data.message);
                console.log(data)
            }
        })
        .catch(error => {
            alert("Error occured");
            console.log(error)
        });
});


attendanceReportForm.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(attendanceReportForm);

    fetch('/api/Attendance/FindAttendance', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                attendanceReportForm.reset();

                const tableBody = document.querySelector('.styled-table-report tbody');
                attendanceReportTable.style.display = "block";
                tableBody.innerHTML = '';

                data.forEach((obj, index) => {
                    const tr = document.createElement('tr');

                    const tdSNo = document.createElement('td');
                    const inputSNo = document.createElement('input');
                    inputSNo.type = 'text';
                    inputSNo.value = index + 1;
                    inputSNo.readOnly = true;
                    inputSNo.style.border = 'none';
                    inputSNo.style.background = 'transparent';
                    tdSNo.appendChild(inputSNo);
                    tr.appendChild(tdSNo);

                    const tdName = document.createElement('td');
                    const inputName = document.createElement('input');
                    inputName.type = 'text';
                    inputName.value = obj.name;
                    inputName.readOnly = true;
                    inputName.style.border = 'none';
                    inputName.style.background = 'transparent';
                    tdName.appendChild(inputName);
                    tr.appendChild(tdName);

                    const tdRollNo = document.createElement('td');
                    const inputRollNo = document.createElement('input');
                    inputRollNo.type = 'text';
                    inputRollNo.value = obj.rollNo;
                    inputRollNo.readOnly = true;
                    inputRollNo.style.border = 'none';
                    inputRollNo.style.background = 'transparent';
                    tdRollNo.appendChild(inputRollNo);
                    tr.appendChild(tdRollNo);

                    const tdClass = document.createElement('td');
                    const inputClass = document.createElement('input');
                    inputClass.type = 'text';
                    inputClass.value = obj.class;
                    inputClass.readOnly = true;
                    inputClass.style.border = 'none';
                    inputClass.style.background = 'transparent';
                    tdClass.appendChild(inputClass);
                    tr.appendChild(tdClass);

                    const tdSection = document.createElement('td');
                    const inputSection = document.createElement('input');
                    inputSection.type = 'text';
                    inputSection.value = obj.section;
                    inputSection.readOnly = true;
                    inputSection.style.border = 'none';
                    inputSection.style.background = 'transparent';
                    tdSection.appendChild(inputSection);
                    tr.appendChild(tdSection);

                    const tdAttendance = document.createElement('td');
                    const inputAttendance = document.createElement('input');
                    inputAttendance.type = 'text';
                    inputAttendance.value = obj.attendance;
                    inputAttendance.readOnly = true;
                    inputAttendance.style.border = 'none';
                    inputAttendance.style.background = 'transparent';
                    tdAttendance.appendChild(inputAttendance);
                    tr.appendChild(tdAttendance);

                    const tdDate = document.createElement('td');
                    const inputDate = document.createElement('input');
                    inputDate.type = 'text';
                    inputDate.value = obj.date;
                    inputDate.readOnly = true;
                    inputDate.style.border = 'none';
                    inputDate.style.background = 'transparent';
                    tdDate.appendChild(inputDate);
                    tr.appendChild(tdDate);

                    tableBody.appendChild(tr);
                });

            } else {
                alert(data.message);
            }
        })
        .catch(error => {
            alert("Error occured");
        });
});