import java.util.Arrays;

public class Sorter {
    /**
     * Сортирует переданный массив целых чисел.
     * Метод изменяет исходный массив.
     * @param array массив для сортировки
     */
    public void sortArray(int[] array) {
        if (array == null) {
            return;
        }
        // Используем встроенную в Java быструю сортировку (Dual-Pivot Quicksort)
        Arrays.sort(array);
    }

    /**
     * Дополнительный метод для демонстрации: возвращает строку с информацией о версии.
     */
    public String getVersion() {
        return "Java Sorter из библиотеки, сконвертированной IKVM";
    }
}
