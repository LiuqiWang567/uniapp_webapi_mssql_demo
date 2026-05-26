"use strict";
const common_vendor = require("../../common/vendor.js");
const _sfc_main = {
  __name: "index",
  setup(__props) {
    const list = common_vendor.ref([]);
    const getUsers = () => {
      common_vendor.index.request({
        url: "http://localhost:5000/api/Test/GetUsers",
        success(res) {
          common_vendor.index.__f__("log", "at pages/index/index.vue:20", res.data);
          list.value = res.data;
        }
      });
    };
    return (_ctx, _cache) => {
      return {
        a: common_vendor.o(getUsers),
        b: common_vendor.f(list.value, (item, k0, i0) => {
          return {
            a: common_vendor.t(item.name),
            b: common_vendor.t(item.age),
            c: common_vendor.t(item.phone),
            d: item.id
          };
        })
      };
    };
  }
};
wx.createPage(_sfc_main);
//# sourceMappingURL=../../../.sourcemap/mp-weixin/pages/index/index.js.map
