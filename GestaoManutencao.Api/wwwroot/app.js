const API_URL = '/api/maintenancerequests';

// DOM Elements
const navLinks = document.querySelectorAll('.nav-links a[data-target]');
const contentSections = document.querySelectorAll('.content-section');
const pageTitle = document.getElementById('page-title');
const pageDesc = document.getElementById('page-desc');

const modal = document.getElementById('request-modal');
const requestForm = document.getElementById('request-form');

let globalRequestsData = [];

// Initialization
document.addEventListener('DOMContentLoaded', () => {
    loadData();
    setupNavigation();
});

// Navigation Setup
function setupNavigation() {
    navLinks.forEach(link => {
        link.addEventListener('click', (e) => {
            e.preventDefault();
            
            // Remove active from all
            navLinks.forEach(l => l.parentElement.classList.remove('active'));
            contentSections.forEach(s => s.classList.remove('active'));
            
            // Add active to current
            link.parentElement.classList.add('active');
            const targetId = link.getAttribute('data-target');
            document.getElementById(targetId).classList.add('active');
            
            // Update Title
            const text = link.textContent.trim();
            pageTitle.textContent = text;
            
            if(targetId === 'sec-inicio') pageDesc.textContent = 'Bem-vindo ao Sistema de Gestão de Manutenção.';
            if(targetId === 'sec-plano') pageDesc.textContent = 'Gerencie todas as requisições de manutenção de sua empresa.';
            if(targetId === 'sec-ordem') pageDesc.textContent = 'Visualize e imprima a ordem de manutenção detalhada.';
            if(targetId === 'sec-dashboard') pageDesc.textContent = 'Gerencie e reporte os indicadores de desempenho chave.';
            if(targetId === 'sec-cadastro') pageDesc.textContent = 'Cadastros básicos para alimentar os formulários.';
            
            // Refresh specifics
            if(targetId === 'sec-ordem') loadOrdemSelector();
        });
    });
}

// Fetch Data
async function loadData() {
    try {
        const response = await fetch(API_URL);
        const data = await response.json();
        globalRequestsData = data;
        
        updateDashboardStats(data);
        renderPlanoTable(data);
        loadOrdemSelector();
    } catch (error) {
        console.error('Error fetching data:', error);
    }
}

// Update Dashboard Statistics
function updateDashboardStats(data) {
    const total = data.length;
    const open = data.filter(r => r.status === 'Em Aberto').length;
    const progress = data.filter(r => r.status === 'Em Andamento').length;
    const completed = data.filter(r => r.status === 'Concluído').length;

    document.getElementById('stat-total').textContent = total;
    document.getElementById('stat-open').textContent = open;
    document.getElementById('stat-progress').textContent = progress;
    document.getElementById('stat-completed').textContent = completed;
}

// Render Table Helper
function getStatusBadge(status) {
    let className = 'status-aberto';
    if (status === 'Em Andamento') className = 'status-andamento';
    if (status === 'Concluído') className = 'status-concluido';
    return `<span class="status-badge ${className}">${status}</span>`;
}

function formatDate(dateStr) {
    if (!dateStr) return '-';
    const d = new Date(dateStr);
    return d.toLocaleDateString('pt-BR');
}
function formatTime(timeStr) {
    if(!timeStr) return '-';
    return timeStr.substring(0,5); // HH:mm
}

// Render Plano de Manutenção Table
function renderPlanoTable(data) {
    const tbody = document.getElementById('plano-table-body');
    tbody.innerHTML = '';
    
    data.forEach(req => {
        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td>#${req.id}</td>
            <td>${formatDate(req.requestDate)}</td>
            <td>${req.requesterName}</td>
            <td>${req.sector}</td>
            <td>${req.type}</td>
            <td>${req.nature}</td>
            <td>${req.priority}</td>
            <td>${getStatusBadge(req.status)}</td>
            <td>
                <button class="btn btn-sm btn-secondary" onclick="editRequest(${req.id})"><i class="fa-solid fa-pen"></i></button>
                <button class="btn btn-sm btn-secondary" style="color:var(--danger-color)" onclick="deleteRequest(${req.id})"><i class="fa-solid fa-trash"></i></button>
            </td>
        `;
        tbody.appendChild(tr);
    });
}

// Ordem de Manutenção
function loadOrdemSelector() {
    const select = document.getElementById('ordem-select');
    select.innerHTML = '<option value="">-- Escolha uma Requisição --</option>';
    
    globalRequestsData.forEach(req => {
        const opt = document.createElement('option');
        opt.value = req.id;
        opt.textContent = `Req #${req.id} - ${req.sector} - ${req.requesterName}`;
        select.appendChild(opt);
    });
}

window.loadOrdemDetails = function(id) {
    const view = document.getElementById('ordem-form-view');
    if(!id) {
        view.style.display = 'none';
        return;
    }
    
    const req = globalRequestsData.find(r => r.id == id);
    if(req) {
        document.getElementById('o-id').textContent = req.id;
        document.getElementById('o-req').textContent = req.requesterName;
        document.getElementById('o-prio').textContent = req.priority;
        document.getElementById('o-setor').textContent = req.sector;
        document.getElementById('o-data').textContent = formatDate(req.requestDate);
        document.getElementById('o-hora').textContent = formatTime(req.requestTime);
        document.getElementById('o-tipo').textContent = req.type;
        document.getElementById('o-nat').textContent = req.nature;
        document.getElementById('o-desc').textContent = req.description;
        
        document.getElementById('o-dini').textContent = req.scheduledDate ? formatDate(req.scheduledDate) : '';
        document.getElementById('o-hini').textContent = '';
        document.getElementById('o-dfim').textContent = req.completionDate ? formatDate(req.completionDate) : '';
        document.getElementById('o-hfim').textContent = '';
        
        document.getElementById('o-serv').textContent = req.servicePerformed || '';
        document.getElementById('o-exec').textContent = req.performerName || '';
        
        view.style.display = 'block';
    }
}

// Modal Functions
window.openModal = function() {
    requestForm.reset();
    document.getElementById('req-id').value = '';
    document.getElementById('modal-title').textContent = 'Nova Requisição';
    modal.classList.add('active');
}

window.closeModal = function() {
    modal.classList.remove('active');
}

// Form Submit
requestForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    
    const id = document.getElementById('req-id').value;
    const isEdit = id !== '';
    
    const payload = {
        requesterName: document.getElementById('req-requester').value,
        sector: document.getElementById('req-sector').value,
        type: document.getElementById('req-type').value,
        nature: document.getElementById('req-nature').value,
        description: document.getElementById('req-desc').value,
        priority: document.getElementById('req-priority').value,
        status: document.getElementById('req-status').value,
        scheduledDate: document.getElementById('req-scheduled').value || null,
        performerName: document.getElementById('req-performer').value || null,
        servicePerformed: document.getElementById('req-service-performed').value || null
    };

    if (isEdit) {
        payload.id = parseInt(id);
        await fetch(`${API_URL}/${id}`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });
    } else {
        await fetch(API_URL, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });
    }

    closeModal();
    loadData();
});

// Edit Request
window.editRequest = async function(id) {
    try {
        const response = await fetch(`${API_URL}/${id}`);
        const data = await response.json();
        
        document.getElementById('req-id').value = data.id;
        document.getElementById('req-requester').value = data.requesterName;
        document.getElementById('req-sector').value = data.sector;
        document.getElementById('req-type').value = data.type;
        document.getElementById('req-nature').value = data.nature;
        document.getElementById('req-priority').value = data.priority;
        document.getElementById('req-status').value = data.status;
        document.getElementById('req-desc').value = data.description;
        
        if (data.scheduledDate) {
            document.getElementById('req-scheduled').value = data.scheduledDate.split('T')[0];
        }
        
        document.getElementById('req-performer').value = data.performerName || '';
        document.getElementById('req-service-performed').value = data.servicePerformed || '';
        
        document.getElementById('modal-title').textContent = 'Editar Requisição';
        modal.classList.add('active');
    } catch (error) {
        console.error('Error fetching request:', error);
    }
}

// Delete Request
window.deleteRequest = async function(id) {
    if (confirm('Tem certeza que deseja excluir esta requisição?')) {
        await fetch(`${API_URL}/${id}`, { method: 'DELETE' });
        loadData();
    }
}
