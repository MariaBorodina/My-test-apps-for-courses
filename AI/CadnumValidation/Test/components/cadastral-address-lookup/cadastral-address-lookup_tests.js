import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';
import { describe, test, expect, beforeEach, jest } from '@jest/globals';
import { CadastralAddressViewModel } from '../../../components/cadastral-address-lookup/CadastralAddressViewModel.js';
import { AddressTypeaheadController } from '../../../components/cadastral-address-lookup/AddressTypeaheadController.js';

function createKoObservable(initialValue) {
  let value = initialValue;
  const observable = function observable(nextValue) {
    if (arguments.length > 0) {
      value = nextValue;
      return observable;
    }
    return value;
  };
  return observable;
}

function readTemplate() {
  const __filename = fileURLToPath(import.meta.url);
  const __dirname = path.dirname(__filename);
  const templatePath = path.resolve(
    __dirname,
    '../../../components/cadastral-address-lookup/cadastral-address-lookup.html'
  );
  return fs.readFileSync(templatePath, 'utf8');
}

function createTypeaheadHarness(service) {
  const vm = new CadastralAddressViewModel(service);
  const inputState = { options: null };
  const $input = {
    typeahead: (options) => {
      inputState.options = options;
    },
  };
  const controller = new AddressTypeaheadController({}, $input, vm);
  controller.attach();
  return { vm, options: inputState.options };
}

describe('cadastral-address-lookup form fields', () => {
  beforeEach(() => {
    global.ko = { observable: createKoObservable };
  });

  describe('Address field (id="cadastral-address-input")', () => {
    test('positive: renders text input with expected lookup attributes', () => {
      const template = readTemplate();
      expect(template).toMatch(/id="cadastral-address-input"/);
      expect(template).toMatch(/type="text"/);
      expect(template).toMatch(/placeholder="Например: Тверская"/);
      expect(template).toMatch(/autocomplete="off"/);
    });

    test('positive: selecting known suggestion updates address text', async () => {
      const row = {
        label: 'г Москва, ул Тверская, д 10',
        cadastralObject: '77:01:0001001:1001',
        cadastralLand: '77:01:0001001:1',
      };
      const service = { suggestAddresses: jest.fn().mockResolvedValue([row]) };
      const { vm, options } = createTypeaheadHarness(service);
      options.source('твер', () => {});
      await Promise.resolve();
      options.updater(row.label);
      expect(vm.addressText()).toBe('г Москва, ул Тверская, д 10');
    });

    test('negative: source returns empty list when service fails', async () => {
      const service = {
        suggestAddresses: jest.fn().mockRejectedValue(new Error('service down')),
      };
      const { options } = createTypeaheadHarness(service);
      const process = jest.fn();
      options.source('твер', process);
      await Promise.resolve();
      expect(process).toHaveBeenCalledWith([]);
    });

    test('negative: selecting unknown label keeps address unchanged', () => {
      const service = {
        suggestAddresses: jest.fn().mockResolvedValue([{ label: 'known' }]),
      };
      const { vm, options } = createTypeaheadHarness(service);
      vm.addressText('baseline');
      options.updater('missing');
      expect(vm.addressText()).toBe('baseline');
    });
  });

  describe('Cadastral object field (data-bind="value: cadastralObject")', () => {
    test('positive: renders readonly input bound to cadastralObject', () => {
      const template = readTemplate();
      expect(template).toMatch(/data-bind="value: cadastralObject"/);
      expect(template).toMatch(/readonly="readonly"/);
      expect(template).toMatch(/placeholder="—"/);
    });

    test('positive: applySuggestion writes cadastral object number', () => {
      const vm = new CadastralAddressViewModel({ suggestAddresses: jest.fn() });
      vm.applySuggestion({ label: 'x', cadastralObject: 770100010011001 });
      expect(vm.cadastralObject()).toBe('770100010011001');
    });

    test('negative: null cadastral object becomes empty string', () => {
      const vm = new CadastralAddressViewModel({ suggestAddresses: jest.fn() });
      vm.applySuggestion({ label: 'x', cadastralObject: null });
      expect(vm.cadastralObject()).toBe('');
    });

    test('negative: undefined row does not mutate cadastral object', () => {
      const vm = new CadastralAddressViewModel({ suggestAddresses: jest.fn() });
      vm.cadastralObject('77:before');
      vm.applySuggestion(undefined);
      expect(vm.cadastralObject()).toBe('77:before');
    });
  });

  describe('Cadastral land field (data-bind="value: cadastralLand")', () => {
    test('positive: renders readonly input bound to cadastralLand', () => {
      const template = readTemplate();
      expect(template).toMatch(/data-bind="value: cadastralLand"/);
      expect(template).toMatch(/readonly="readonly"/);
      expect(template).toMatch(/placeholder="—"/);
    });

    test('positive: applySuggestion writes cadastral land number', () => {
      const vm = new CadastralAddressViewModel({ suggestAddresses: jest.fn() });
      vm.applySuggestion({ label: 'x', cadastralLand: 77010001001 });
      expect(vm.cadastralLand()).toBe('77010001001');
    });

    test('negative: null cadastral land becomes empty string', () => {
      const vm = new CadastralAddressViewModel({ suggestAddresses: jest.fn() });
      vm.applySuggestion({ label: 'x', cadastralLand: null });
      expect(vm.cadastralLand()).toBe('');
    });

    test('negative: unknown selection does not mutate cadastral land', () => {
      const service = {
        suggestAddresses: jest.fn().mockResolvedValue([{ label: 'known' }]),
      };
      const { vm, options } = createTypeaheadHarness(service);
      vm.cadastralLand('77:land:before');
      options.updater('missing');
      expect(vm.cadastralLand()).toBe('77:land:before');
    });
  });
});
