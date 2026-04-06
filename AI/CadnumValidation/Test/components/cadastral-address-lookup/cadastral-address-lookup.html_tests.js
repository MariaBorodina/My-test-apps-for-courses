import assert from 'assert/strict';
import { readFileSync } from 'fs';
import { fileURLToPath } from 'url';
import { dirname, resolve } from 'path';
import { CadastralAddressViewModel } from '../../../components/cadastral-address-lookup/CadastralAddressViewModel.js';

const __filename = fileURLToPath(import.meta.url);
const __dirname = dirname(__filename);

const htmlPath = resolve(
  __dirname,
  '../../../components/cadastral-address-lookup/cadastral-address-lookup.html'
);
const html = readFileSync(htmlPath, 'utf8');

const tests = [];
function test(name, fn) {
  tests.push({ name, fn });
}

// Jest-style mock helper for isolated unit tests.
const jest = {
  fn(impl) {
    const calls = [];
    const mockFn = (...args) => {
      calls.push(args);
      return impl ? impl(...args) : undefined;
    };
    mockFn.mock = { calls };
    return mockFn;
  },
};

function createKoStub() {
  return {
    observable(initial) {
      let value = initial;
      const accessor = function observableAccessor(next) {
        if (arguments.length === 0) return value;
        value = next;
        return value;
      };
      return accessor;
    },
  };
}

function createViewModel() {
  globalThis.ko = createKoStub();
  const suggestAddresses = jest.fn(async () => []);
  const service = { suggestAddresses };
  const vm = new CadastralAddressViewModel(service);
  return { vm, suggestAddresses };
}

function contains(pattern) {
  return pattern.test(html);
}

// Address input field tests (2 positive, 2 negative)
test('Address field: id cadastral-address-input exists', () => {
  assert.equal(contains(/id="cadastral-address-input"/), true);
});

test('Address field: placeholder is present for user hint', () => {
  assert.equal(contains(/placeholder="Например: Тверская"/), true);
});

test('Address field: must not be readonly', () => {
  const addressBlock = html.match(/<input[\s\S]*?id="cadastral-address-input"[\s\S]*?\/>/);
  assert.ok(addressBlock, 'Address input block should exist');
  assert.equal(/readonly=/.test(addressBlock[0]), false);
});

test('Address field: must not be bound to cadastralObject/cadastralLand', () => {
  const addressBlock = html.match(/<input[\s\S]*?id="cadastral-address-input"[\s\S]*?\/>/);
  assert.ok(addressBlock, 'Address input block should exist');
  assert.equal(/data-bind="value:\s*(cadastralObject|cadastralLand)"/.test(addressBlock[0]), false);
});

// Cadastral object field tests (2 positive, 2 negative)
test('Object field: knockout binding uses cadastralObject', () => {
  assert.equal(contains(/data-bind="value:\s*cadastralObject"/), true);
});

test('Object field: readonly attribute exists', () => {
  const objectBlock = html.match(/<input[\s\S]*?data-bind="value:\s*cadastralObject"[\s\S]*?\/>/);
  assert.ok(objectBlock, 'Object cadastral input block should exist');
  assert.equal(/readonly="readonly"/.test(objectBlock[0]), true);
});

test('Object field: applySuggestion sets cadastralObject from selected row', () => {
  const { vm } = createViewModel();
  vm.applySuggestion({
    label: 'г Москва, ул Тверская, д 10',
    cadastralObject: 12345,
    cadastralLand: '77:01:0001001:1',
  });
  assert.equal(vm.cadastralObject(), '12345');
});

test('Object field: applySuggestion clears cadastralObject when source value is null', () => {
  const { vm } = createViewModel();
  vm.applySuggestion({
    label: 'г Москва, ул Тверская, д 10',
    cadastralObject: null,
    cadastralLand: '77:01:0001001:1',
  });
  assert.equal(vm.cadastralObject(), '');
});

// Cadastral land field tests (2 positive, 2 negative)
test('Land field: knockout binding uses cadastralLand', () => {
  assert.equal(contains(/data-bind="value:\s*cadastralLand"/), true);
});

test('Land field: readonly attribute exists', () => {
  const landBlock = html.match(/<input[\s\S]*?data-bind="value:\s*cadastralLand"[\s\S]*?\/>/);
  assert.ok(landBlock, 'Land cadastral input block should exist');
  assert.equal(/readonly="readonly"/.test(landBlock[0]), true);
});

test('Land field: applySuggestion sets cadastralLand from selected row', () => {
  const { vm } = createViewModel();
  vm.applySuggestion({
    label: 'г Москва, ул Тверская, д 10',
    cadastralObject: '77:01:0001001:1001',
    cadastralLand: 900,
  });
  assert.equal(vm.cadastralLand(), '900');
});

test('Land field: applySuggestion clears cadastralLand when source value is undefined', () => {
  const { vm } = createViewModel();
  vm.applySuggestion({
    label: 'г Москва, ул Тверская, д 10',
    cadastralObject: '77:01:0001001:1001',
  });
  assert.equal(vm.cadastralLand(), '');
});

async function run() {
  let passed = 0;
  for (const t of tests) {
    try {
      await t.fn();
      passed += 1;
      console.log(`PASS: ${t.name}`);
    } catch (error) {
      console.error(`FAIL: ${t.name}`);
      console.error(error && error.stack ? error.stack : error);
      process.exit(1);
    }
  }
  console.log(`Completed ${passed}/${tests.length} tests`);
}

run();
