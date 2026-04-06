import { DadataMockService } from './DadataMockService.js';

export class CadastralAddressViewModel {
  constructor(service = new DadataMockService()) {
    this._service = service;
    this.addressText = ko.observable('');
    this.cadastralObject = ko.observable('');
    this.cadastralLand = ko.observable('');
  }

  /** Применить выбранную подсказку (данные как от API после нормализации). */
  applySuggestion(row) {
    if (!row) return;
    this.addressText(row.label || '');
    this.cadastralObject(row.cadastralObject != null ? String(row.cadastralObject) : '');
    this.cadastralLand(row.cadastralLand != null ? String(row.cadastralLand) : '');
  }

  /** Сервис подсказок (для typeahead source). */
  get suggestionService() {
    return this._service;
  }
}
