import { defineConfig } from 'vitest/config';

export default defineConfig({
    // tsconfig.json extends ./temp/tsconfig.cocos.json, which only exists after the Cocos editor
    // has opened the project, so the tests use their own compiler settings (a string makes Vite skip the lookup)
    esbuild: {
        tsconfigRaw: JSON.stringify({
            compilerOptions: {
                target: 'ES2020',
                useDefineForClassFields: false,
            },
        }),
    },
    test: {
        include: ['tests/**/*.test.ts'],
    },
});
