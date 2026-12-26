# Changelog

## [4.5.0](https://github.com/eQuantic/core-api-crud/compare/v4.4.0...v4.5.0) (2026-12-26)

### Features

* move to core-ddd 7.6 and core-api 6.7 ([#22](https://github.com/eQuantic/core-api-crud/issues/22)) ([cb65fdc](https://github.com/eQuantic/core-api-crud/commit/cb65fdc22a856adba4edd65dbce687b8283f063e))

## [4.4.0](https://github.com/eQuantic/core-api-crud/compare/v4.3.0...v4.4.0) (2026-12-25)

### Features

* move to core-ddd 7.5 and core-api 6.5, and let a service say what a query string may reach ([#21](https://github.com/eQuantic/core-api-crud/issues/21)) ([ea497cd](https://github.com/eQuantic/core-api-crud/commit/ea497cd975f6a51c8738bccd9e49367f9541eec9))

## [4.3.0](https://github.com/eQuantic/core-api-crud/compare/v4.2.1...v4.3.0) (2026-12-22)

### Features

* move to core-ddd 7.3 and core-api 6.3 ([#20](https://github.com/eQuantic/core-api-crud/issues/20)) ([95bc413](https://github.com/eQuantic/core-api-crud/commit/95bc4136d5dda4fe871a214116ae1d724ccdca14)), closes [#19](https://github.com/eQuantic/core-api-crud/issues/19)

## [4.2.1](https://github.com/eQuantic/core-api-crud/compare/v4.2.0...v4.2.1) (2026-11-20)

### Bug Fixes

* **deps:** move to core-api 6.2.1 and core-ddd 7.2.1 ([#17](https://github.com/eQuantic/core-api-crud/issues/17)) ([b7e26e4](https://github.com/eQuantic/core-api-crud/commit/b7e26e40cbddedd36ed72df66829d9d730a1f07b)), closes [#16](https://github.com/eQuantic/core-api-crud/issues/16)

## [4.2.0](https://github.com/eQuantic/core-api-crud/compare/v4.1.0...v4.2.0) (2026-11-18)

### Features

* move to core-api 6.2 and core-ddd 7.2 ([#15](https://github.com/eQuantic/core-api-crud/issues/15)) ([6ed8678](https://github.com/eQuantic/core-api-crud/commit/6ed8678dfde532c1f04c583c248b2b770c015dd7)), closes [#14](https://github.com/eQuantic/core-api-crud/issues/14)

## [4.1.0](https://github.com/eQuantic/core-api-crud/compare/v4.0.0...v4.1.0) (2026-11-15)

### Features

* move to core-api 6.1 and core-ddd 7.1 ([#13](https://github.com/eQuantic/core-api-crud/issues/13)) ([2a4a280](https://github.com/eQuantic/core-api-crud/commit/2a4a2807fbb68fa4ffc890723b94f7076abee508)), closes [#12](https://github.com/eQuantic/core-api-crud/issues/12)

## [4.0.0](https://github.com/eQuantic/core-api-crud/compare/v3.0.0...v4.0.0) (2026-11-15)

### ⚠ BREAKING CHANGES

* users get core-api 6.0 and core-ddd 7.0 through these packages. The ServiceRegistry overload of AddEndpointModules is gone (it now extends IServiceCollection), Lamar no longer comes through them, and eQuantic.Core.Application no longer brings an IoC container.

### Features

* move to core-api 6.0 and core-ddd 7.0 ([#11](https://github.com/eQuantic/core-api-crud/issues/11)) ([b1eb157](https://github.com/eQuantic/core-api-crud/commit/b1eb157427ab88605b938fa9b4cac3c55e6066d1)), closes [#10](https://github.com/eQuantic/core-api-crud/issues/10)

## [3.0.0](https://github.com/eQuantic/core-api-crud/compare/v2.0.0...v3.0.0) (2026-11-14)

### ⚠ BREAKING CHANGES

* core-api-crud now depends on core-api 5.0, which crosses several majors: IEntity lives in eQuantic.Core.DataModel (core-api 4.0), EntityBase<TKey> compares by identity instead of by reference (core-ddd 5.0), and the repositories come from eQuantic.Core.Data 7.0, which changes what some existing calls do, such as a duplicate key surfacing as DuplicateKeyException at commit (core-ddd 6.0). Applications get all of them through core-api-crud.

### Features

* move to core-api 5.0 and publish through trusted publishing ([#9](https://github.com/eQuantic/core-api-crud/issues/9)) ([7f4fe2a](https://github.com/eQuantic/core-api-crud/commit/7f4fe2ac8431e90e3d27beecdbfb5bc432991731))

## [2.0.0](https://github.com/eQuantic/core-api-crud/compare/v1.9.1...v2.0.0) (2026-07-21)

### ⚠ BREAKING CHANGES

* repository/service contracts move to eQuantic.Core.Data v5 (two-argument
repositories); the DTO->entity filter/sort casting hooks are redesigned around ExpressionCast;
the CRUD client's paged-list query is built from the typed query builders.

### Features

* controllers option + migrate to eQuantic.Core.Data v5 ([fedd9aa](https://github.com/eQuantic/core-api-crud/commit/fedd9aaa000338af27fa883fa2fec958ea4d229b))
