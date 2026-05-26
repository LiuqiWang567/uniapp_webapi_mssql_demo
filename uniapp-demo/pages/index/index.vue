<template>
  <view class="content">
    <button type="primary" @click="getUsers">获取数据库用户列表</button>
    
    <!-- 注意这里：把 Name/Age/Phone 改成 name/age/phone -->
    <view v-for="item in list" :key="item.id" style="margin:15rpx;">
      姓名：{{ item.name }}，年龄：{{ item.age }}，手机：{{ item.phone }}
    </view>
  </view>
</template>

<script setup>
import { ref } from 'vue'
const list = ref([])

const getUsers = () => {
  uni.request({
    url: 'http://localhost:5000/api/Test/GetUsers',
    success(res) {
      console.log(res.data)
      list.value = res.data
    }
  })
}
</script>