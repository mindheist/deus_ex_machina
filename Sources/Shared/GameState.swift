public struct GameState: Equatable {
    public private(set) var chapter: Int
    public private(set) var score: Int

    public init(chapter: Int = 1, score: Int = 0) {
        self.chapter = chapter
        self.score = score
    }

    public mutating func advanceChapter() {
        chapter += 1
    }

    public mutating func addScore(_ points: Int) {
        score += max(points, 0)
    }
}
