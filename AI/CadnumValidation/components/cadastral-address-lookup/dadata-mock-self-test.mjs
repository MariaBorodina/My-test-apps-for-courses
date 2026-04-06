/**
 * Самопроверка mock-сервиса без node:test (совместимость со старыми версиями Node).
 */
import assert from 'assert/strict';
import { DadataMockService } from './DadataMockService.js';

async function main() {
  const s = new DadataMockService();

  assert.deepEqual(await s.suggestAddresses(''), []);
  assert.deepEqual(await s.suggestAddresses('   '), []);

  const r = await s.suggestAddresses('тверск');
  assert.ok(r.length >= 1);
  assert.ok(r.every((x) => x.label.toLowerCase().includes('тверск')));
  assert.ok(r[0].cadastralObject);
  assert.ok(r[0].cadastralLand);

  console.log('DadataMockService: OK');
}

main().catch((e) => {
  console.error(e);
  process.exit(1);
});
