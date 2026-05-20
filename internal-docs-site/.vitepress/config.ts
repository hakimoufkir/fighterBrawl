import { defineConfig } from 'vitepress'

export default defineConfig({
  title: 'Fighting Game Internal Wiki',
  description: 'Internal developer documentation for the Unity fighting game project.',
  cleanUrls: true,
  lastUpdated: false,
  themeConfig: {
    logo: '/logo.svg',
    nav: [
      { text: 'Home', link: '/' },
      { text: 'Onboarding', link: '/onboarding/' },
      { text: 'Architecture', link: '/architecture/' },
      { text: 'Combat', link: '/combat/' },
      { text: 'Unity Setup', link: '/unity/' },
      { text: 'Troubleshooting', link: '/troubleshooting/' },
      { text: 'Glossary', link: '/glossary/' }
    ],
    sidebar: [
      {
        text: 'Start Here',
        items: [
          { text: 'Overview', link: '/' },
          { text: 'Onboarding Guide', link: '/onboarding/' },
          { text: 'Getting Started', link: '/onboarding/getting-started' },
          { text: 'Daily Workflow', link: '/onboarding/daily-workflow' },
          { text: 'Learning Path', link: '/onboarding/learning-path' }
        ]
      },
      {
        text: 'Architecture',
        collapsed: false,
        items: [
          { text: 'Architecture Overview', link: '/architecture/' },
          { text: 'Project Structure', link: '/architecture/project-structure' },
          { text: 'Gameplay Loop', link: '/architecture/gameplay-loop' },
          { text: 'Data Flow', link: '/architecture/data-flow' },
          { text: 'Events and State', link: '/architecture/events-and-state' },
          { text: 'Networking', link: '/architecture/networking' }
        ]
      },
      {
        text: 'Gameplay Systems',
        collapsed: false,
        items: [
          { text: 'Combat Overview', link: '/combat/' },
          { text: 'Attacks and Combos', link: '/combat/attacks-and-combos' },
          { text: 'Hitboxes and Hurtboxes', link: '/combat/hitboxes-and-hurtboxes' },
          { text: 'Damage and Blocking', link: '/combat/damage-and-blocking' },
          { text: 'Frame Data and Buffering', link: '/combat/frame-data-and-buffering' },
          { text: 'Mobile Controls', link: '/mobile-controls/' },
          { text: 'Visual Effects', link: '/visual-effects/' },
          { text: 'UI/UX', link: '/ui-ux/' },
          { text: 'AI Systems', link: '/ai/' }
        ]
      },
      {
        text: 'Unity Setup',
        collapsed: false,
        items: [
          { text: 'Setup Overview', link: '/unity/' },
          { text: 'Scenes', link: '/unity/scenes' },
          { text: 'Prefabs', link: '/unity/prefabs' },
          { text: 'Animator Setup', link: '/unity/animator' },
          { text: 'Tags, Layers, Physics', link: '/unity/tags-layers-physics' },
          { text: 'Inspector References', link: '/unity/inspector-references' },
          { text: 'Character Pipeline', link: '/character-pipeline/' }
        ]
      },
      {
        text: 'Support',
        collapsed: false,
        items: [
          { text: 'Troubleshooting', link: '/troubleshooting/' },
          { text: 'Common Unity Mistakes', link: '/troubleshooting/common-mistakes' },
          { text: 'Animator Issues', link: '/troubleshooting/animator-issues' },
          { text: 'Networking Issues', link: '/troubleshooting/networking-issues' },
          { text: 'Prefab Issues', link: '/troubleshooting/prefab-issues' },
          { text: 'Glossary', link: '/glossary/' },
          { text: 'Maintenance Rules', link: '/maintenance/' },
          { text: 'Changelog', link: '/maintenance/changelog' }
        ]
      }
    ],
    socialLinks: [],
    search: {
      provider: 'local'
    },
    footer: {
      message: 'Internal documentation for learning, debugging, and extending the fighting game.',
      copyright: 'Maintained with the project.'
    }
  }
})
