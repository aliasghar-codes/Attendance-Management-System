const table = document.querySelector('.styled-table');
const tableBody = table.querySelector('tbody');

async function loadStudents() {
    try {
        const response = await fetch('/api/teacherApi/GetAllStudents', {
            method: 'GET',
            credentials: 'include'
        }); console.log(response);
        if (!response.ok) {
            const errorData = await response.json().catch(() => null);
            const message = errorData && errorData.message ? errorData.message : 'Failed to fetch students';
            alert(message);
            return;
        }

        const students = await response.json();

        tableBody.innerHTML = '';

        students.forEach((s, index) => {
            const tr = document.createElement('tr');

            const tdIndex = document.createElement('td');
            tdIndex.textContent = (index + 1).toString();
            tr.appendChild(tdIndex);

            const tdName = document.createElement('td');
            tdName.textContent = s.Name || s.name || '';
            tr.appendChild(tdName);

            const tdRoll = document.createElement('td');
            tdRoll.textContent = s.RollNo || s.rollNo || '';
            tr.appendChild(tdRoll);

            tableBody.appendChild(tr);
        });

    } catch (err) {
        console.error('Error loading students:', err);
        alert('Error loading students.');
    }
};

loadStudents();